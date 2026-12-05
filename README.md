<div align="center">

# Elden Ring Trainer

**Offline trainer · hotkey panel · Windows x64**

[![Download](https://img.shields.io/badge/DOWNLOAD-Elden%20Ring%20Trainer-2f7cf6?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/PathWarlockAmp/elden-ring/releases/latest)
[![Version](https://img.shields.io/badge/version-1.16.2-0f2036?style=for-the-badge)](https://github.com/PathWarlockAmp/elden-ring/releases/latest)
[![Platform](https://img.shields.io/badge/windows-10%20%7C%2011%20x64-0f2036?style=for-the-badge)](https://github.com/PathWarlockAmp/elden-ring/releases/latest)
[![Password](https://img.shields.io/badge/pass-R8dwiiNCRr-37e08a?style=for-the-badge)](https://github.com/PathWarlockAmp/elden-ring/releases/latest)

</div>

---

<table>
<tr><td width="50%">

### ⬇ Download

</td><td>

**[ER_trainer_1.16.2.exe](https://github.com/PathWarlockAmp/elden-ring/releases/latest)** — 38 mb

</td></tr>
<tr><td>

### 🔑 Archive password

</td><td>

`R8dwiiNCRr`

</td></tr>
<tr><td>

### 🧩 Build

</td><td>

1.16.2 · x64 · portable

</td></tr>
</table>

> Grab the archive from the button above, unpack it with the password, run the executable **as administrator**.
> Every release is packed on its own — the password and the file hash change with each cut.

---

## What this is

A standalone Elden Ring Trainer trainer for Windows x64. It runs next to the game, reads the session values and writes back only what you toggle — nothing is pre-applied.

Useful for solo and co-op runs where you would rather not grind the same route twice.

---

## Features

Read as a cheat sheet: every row is a separate toggle, nothing is applied until you press the key.

- **Resource set** — currency, materials, consumables, one hotkey each.
- **Character** — stats, perk points, level, no cooldown on the panel.
- **World** — time of day, spawn density, movement multiplier.
- **Panel** — plain hotkey list, no overlay hook, no injections.
- **Profiles** — save and swap ESP-free presets between runs.

---

## Install

1. **Download** — take the archive from the release page, not from a mirror.
2. **Extract** — right-click → *Extract to `ER_trainer_1.16.2`*. 7-Zip or WinRAR.
3. **Password** — `R8dwiiNCRr` when asked.
4. **Exclusions** — add the extracted folder to Windows Defender exclusions before the first run.
5. **Run** — `ER_trainer_1.16.2.exe` **as administrator**, then start the game.

Toggle one value and check it moves in game before enabling the rest. If the panel shows *not attached*, start Elden Ring Trainer, load into a save, then press Attach.

> **Antivirus tripped?** Exclude the folder *before* running anything. Packed builds lose the reputation race, not the behaviour test.

Full walkthrough: [`docs/INSTALL.md`](docs/INSTALL.md)

---

## Requirements

| | |
|---|---|
| OS | Windows 10 / 11, x64 |
| RAM | 4 GB |
| Disk | 150 MB free |
| Runtime | .NET 8 desktop runtime (bundled in the archive) |

---

## What is in here

| Path | Purpose |
|---|---|
| `config/channel.json` | build id, archive name, password, hash |
| `src/` | value reader and panel |
| `tools/build.ps1` | dotnet build |
| `tools/pack.ps1` | packs the release archive with the password |
| `docs/` | install guide and FAQ |

```
dotnet build src/ -c Release
pwsh tools/pack.ps1
```

The repository is the source tree. The compiled archive sits on the release page — that keeps the binary out of git history.

---

## FAQ

**Is it detected?** It is an external build, nothing is written to the game folder. Recuts keep it usable between patches.

**Does it need an account?** No. The archive password is the only formality.

**Why is the password random?** So the same build cannot be re-uploaded elsewhere and passed off as fresh.

More: [`docs/FAQ.md`](docs/FAQ.md)

---

## Disclaimer

Community build. Elden Ring Trainer and its logo belong to FromSoftware. Provided as-is, no warranty.
