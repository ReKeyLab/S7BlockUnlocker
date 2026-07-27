# NOTICE — Intended Use, Legal & Security

## Purpose

**S7 Unblocker** is a research and recovery utility that removes know-how block
protection from **offline STEP 7 project files that the user already possesses**
(Siemens S7-300 / S7-400, STEP 7 Classic).

It is intended for:

- **Lawful recovery** of access to a project by its rightful owner when a
  know-how password has been lost;
- **Education** and **security research** in industrial automation.

## How it works (for transparency / audit)

The know-how-protection flag of a block is stored in the project's `SUBBLK.DBF`
record, in the `PASSWORD` field (value `3` for a protected block). The tool
changes that field back to `0` in an **offline copy** of the project file.

- It performs **no cryptographic password brute force**.
- It does **not** connect to a PLC, perform network operations, or attack
  running equipment.
- It contains **no exploit** against live systems.

The mechanism is analogous to the well-known open-source `s7-can-opener`.

## Authorized use only

Use this software **only** on projects and equipment that you **own**, or that
you have **written permission** from the owner to work with. Unauthorized access
to systems that are not yours is illegal in most jurisdictions.

**Prohibited:** using the tool to gain unauthorized access to third-party
projects, equipment, or intellectual property; any use that violates applicable
law in your jurisdiction.

The user bears **full responsibility** for how the tool is used.

## No warranty

The software is provided "AS IS", without warranty of any kind. Always work on a
**copy** of the project; the authors accept **no liability** for data loss,
damage, or any consequences of use or misuse.

## Trademarks

*Siemens*, *SIMATIC*, *STEP 7* and related marks are trademarks of Siemens AG.
This project is **independent** and is **not** affiliated with, endorsed by, or
sponsored by Siemens AG. Product names are used **descriptively only**, to
indicate compatibility.

## Reporting

If you are a rights holder and believe this repository contains material that
should not be published, contact **ReKeyLab@gmail.com** and it will be reviewed
promptly.
