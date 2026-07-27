# S7BlockUnlocker

A research utility for removing **know-how protection** from STEP 7 program
blocks (Classic, S7-300/400) from **offline project files owned by the user**.
Intended for lawful recovery of access by the rightful owner of the
project/equipment when a password is lost, as well as for education and
security research in industrial automation.

## Download

Grab the latest build from the **[Releases page](../../releases/latest)**.

| Build | Size | Requirement |
|-------|------|-------------|
| **Compact (x86)** | a few MB | needs **[.NET Desktop Runtime 8 (x86)](https://dotnet.microsoft.com/download/dotnet/8.0/runtime?cid=getdotnetcore&runtime=desktop)**, installed once |
| **Self-contained (x86)** | ~144 MB | none — runs as-is |

> **Antivirus / SmartScreen note:** the released binaries are unsigned, so Windows
> SmartScreen or some antivirus engines may flag this download. That is a false
> positive common to security and recovery tools — the full source is in this
> repository, so you can review it and build the tool yourself if you prefer.

## Purpose

- Works **only** with local STEP 7 project files the user already has.
- Does **not** connect to a PLC, perform any network operations or attacks,
  and contains no exploits against running equipment.
- Does not circumvent DRM on a copyrighted work — it operates on access
  control of industrial equipment/projects.

## How it works (brief, for audit)

The know-how-protection flag of a block is stored in the project's `SUBBLK.DBF`
record, in the `PASSWORD` field. For a protected block this field equals `3`.
Removing protection means changing that field back to `0` in an offline copy of
the project file; no cryptographic password recovery is performed. The mechanism
is analogous to the well-known open-source `s7-can-opener`.

## Lawful use

Use this tool **only** on projects and equipment you own, or that you have
written permission from the owner to work with. Unauthorized access to systems
that are not yours is illegal in most jurisdictions. The user bears full
responsibility for how the tool is used.

## Build

.NET solution (`S7BlockUnlocker.slnx`), GUI project `S7BlockUnlocker.Gui`.
Prebuilt binaries are attached to each [release](../../releases/latest).

```
dotnet build S7BlockUnlocker.Gui/S7BlockUnlocker.Gui.csproj -c Release
```

Requires the .NET 8 SDK; target framework `net8.0-windows` (WinForms).

---

**DISCLAIMER.** This tool is provided for lawful password/know-how recovery by
the rightful owner of the STEP 7 project/equipment, and for security research
and education. Do not use it against systems or projects you do not own or lack
written authorization to work with. The authors accept no liability for misuse.

See **[NOTICE.md](NOTICE.md)** for intended use, legal, security and trademark information.
