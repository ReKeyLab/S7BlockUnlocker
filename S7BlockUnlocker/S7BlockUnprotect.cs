using System.Text;

namespace S7BlockUnlocker;

/// <summary>A single protected (know-how) block: class + number.</summary>
public sealed class ProtectedBlock
{
    public required string Kind { get; init; }   // OB/FB/FC/DB (or "typ NNNNN" if the class is unknown)
    public required string Number { get; init; } // BLKNUMBER, raw (e.g. "00126")

    /// <summary>Key for selection/matching (class + number).</summary>
    public (string Kind, string Number) Key => (Kind, Number);

    public override string ToString() => $"{Kind} {Number.TrimStart('0').PadLeft(1, '0')}";
}

/// <summary>Result of processing a single SUBBLK.DBF.</summary>
public sealed class DbfResult
{
    public required string DbfFile { get; init; }
    public List<ProtectedBlock> Protected { get; } = new(); // unique blocks (by OBJECTID)
    public int Cleared { get; set; }                          // how many blocks were unlocked
    public string? BackupPath { get; set; }
    public string? Error { get; set; }
}

/// <summary>
/// Removes know-how protection from blocks of a classic STEP 7 project (S7-300/400) — analogous to s7canopener.
///
/// Blocks are stored in &lt;project&gt;\ombstx\offline\&lt;hex&gt;\SUBBLK.DBF (dBASE III). The protection marker is
/// the numeric field PASSWORD = 3 (normal blocks = 0). A logical block = all records sharing one OBJECTID
/// (a block may have several representation records). Removal = writing 0 into PASSWORD of all records
/// of the block (in-place byte edit), with a .bak backup.
/// </summary>
public static class S7BlockUnprotect
{
    public const int ProtectedPasswordValue = 3;

    private static readonly Dictionary<string, string> PrimaryTypes = new()
    {
        ["00008"] = "OB", ["00010"] = "DB", ["00012"] = "FC", ["00014"] = "FB",
    };

    private sealed record Field(string Name, int Pos, int Len);

    private sealed class Dbf
    {
        public required byte[] Data;
        public required int RecordCount;
        public required int HeaderSize;
        public required int RecordSize;
        public required IReadOnlyList<Field> Fields;
        public Field? Find(string name) =>
            Fields.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private static Dbf Parse(byte[] d)
    {
        if (d.Length < 32) throw new InvalidDataException("File too small to be a DBF.");
        int nrec = BitConverter.ToInt32(d, 4);
        int hdrSize = BitConverter.ToUInt16(d, 8);
        int recSize = BitConverter.ToUInt16(d, 10);
        if (hdrSize < 33 || recSize < 1 || hdrSize > d.Length)
            throw new InvalidDataException("Invalid DBF header.");

        var fields = new List<Field>();
        int off = 32, pos = 1;
        while (off + 32 <= d.Length && d[off] != 0x0D)
        {
            int nameEnd = Array.IndexOf(d, (byte)0, off, 11);
            int nameLen = (nameEnd < 0 ? off + 11 : nameEnd) - off;
            fields.Add(new Field(Encoding.ASCII.GetString(d, off, nameLen), pos, d[off + 16]));
            pos += d[off + 16];
            off += 32;
        }
        return new Dbf { Data = d, RecordCount = nrec, HeaderSize = hdrSize, RecordSize = recSize, Fields = fields };
    }

    /// <summary>Recursively finds all SUBBLK.DBF files in the project folder (case-insensitive).</summary>
    public static List<string> FindSubblkFiles(string projectRoot)
    {
        string root = File.Exists(projectRoot) ? Path.GetDirectoryName(projectRoot)! : projectRoot;
        return Directory.EnumerateFiles(root, "*.dbf", SearchOption.AllDirectories)
            .Where(p => string.Equals(Path.GetFileName(p), "SUBBLK.DBF", StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static DbfResult Scan(string dbfPath) => Process(dbfPath, apply: false, backup: false, selected: null);

    public static List<DbfResult> ScanProject(string projectRoot)
        => FindSubblkFiles(projectRoot).Select(Scan).Where(r => r.Protected.Count > 0 || r.Error is not null).ToList();

    /// <summary>
    /// Removes protection in the project. <paramref name="selected"/> = null → from all blocks;
    /// otherwise only from blocks whose (class, number) is present in the set.
    /// </summary>
    public static List<DbfResult> UnprotectProject(string projectRoot,
        IReadOnlyCollection<(string Kind, string Number)>? selected, bool backup = true)
    {
        var set = selected is null ? null : new HashSet<(string, string)>(selected);
        return FindSubblkFiles(projectRoot).Select(f => Process(f, apply: true, backup, set))
            .Where(r => r.Cleared > 0 || r.Error is not null).ToList();
    }

    private static DbfResult Process(string dbfPath, bool apply, bool backup, HashSet<(string, string)>? selected)
    {
        var res = new DbfResult { DbfFile = dbfPath };
        try
        {
            byte[] d = File.ReadAllBytes(dbfPath);
            var dbf = Parse(d);
            var pwd = dbf.Find("PASSWORD");
            var oid = dbf.Find("OBJECTID");
            var styp = dbf.Find("SUBBLKTYP");
            var bnum = dbf.Find("BLKNUMBER");
            if (pwd is null || oid is null || styp is null || bnum is null) return res;

            // Group protected (PASSWORD=3) records by OBJECTID — these are the logical blocks.
            var groups = new Dictionary<string, (string Kind, string Number, List<int> Recs)>();
            for (int i = 0; i < dbf.RecordCount; i++)
            {
                int rec = dbf.HeaderSize + i * dbf.RecordSize;
                if (rec + dbf.RecordSize > d.Length) break;
                if (d[rec] == 0x2A) continue;
                if (ReadNumeric(d, rec + pwd.Pos, pwd.Len) != ProtectedPasswordValue) continue;

                string id = ReadText(d, rec + oid.Pos, oid.Len);
                string typ = ReadText(d, rec + styp.Pos, styp.Len);
                string num = ReadText(d, rec + bnum.Pos, bnum.Len);

                if (!groups.TryGetValue(id, out var g)) g = ("", num, new List<int>());
                g.Recs.Add(rec);
                // take class/number from the "primary" record (OB/FB/FC/DB); the rest are parallel representations
                if (PrimaryTypes.TryGetValue(typ, out string? kind)) { g.Kind = kind; g.Number = num; }
                groups[id] = g;
            }

            bool dirty = false;
            foreach (var g in groups.Values)
            {
                string kind = g.Kind.Length > 0 ? g.Kind : "typ?";
                var block = new ProtectedBlock { Kind = kind, Number = g.Number };
                res.Protected.Add(block);

                if (!apply) continue;
                if (selected is not null && !selected.Contains(block.Key)) continue;

                foreach (int rec in g.Recs)
                    WriteNumeric(d, rec + pwd.Pos, pwd.Len, 0);
                res.Cleared++;
                dirty = true;
            }

            if (apply && dirty)
            {
                if (backup) res.BackupPath = MakeBackup(dbfPath);
                File.WriteAllBytes(dbfPath, d);
            }
        }
        catch (Exception ex) { res.Error = ex.Message; }
        return res;
    }

    private static string MakeBackup(string path)
    {
        string bak = path + ".bak";
        for (int n = 1; File.Exists(bak); n++) bak = path + ".bak" + n;
        File.Copy(path, bak);
        return bak;
    }

    private static int ReadNumeric(byte[] d, int pos, int len)
    {
        string s = Encoding.ASCII.GetString(d, pos, len).Trim();
        return int.TryParse(s, out int v) ? v : 0;
    }

    private static void WriteNumeric(byte[] d, int pos, int len, int value)
    {
        string s = value.ToString();
        if (s.Length > len) s = s[^len..];
        s = s.PadLeft(len, ' ');
        for (int k = 0; k < len; k++) d[pos + k] = (byte)s[k];
    }

    private static string ReadText(byte[] d, int pos, int len)
        => Encoding.ASCII.GetString(d, pos, len).Split('\0')[0].Trim();
}
