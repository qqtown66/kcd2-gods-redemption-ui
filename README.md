# KCD2: God's Redemption — Optional F5 Overlay & 3D Spatial SFX

Open-source bilingual companion overlay, 3D spatial audio mixer, and one-click installer for [**God's Redemption**](https://www.nexusmods.com/kingdomcomedeliverance2/mods/4176) (*Kingdom Come: Deliverance II*).

> **Why is this hosted on GitHub?**  
> Nexus Mods' automated scanner quarantines archives containing unsigned executables (`.exe`) and installer scripts. Hosting the optional F5 overlay here with full, auditable C# and PowerShell source keeps the main Nexus download 100% pure `.pak` (Vortex-ready & green-scanned), while giving players a seamless one-click setup for the F5 panel, 3D spatial SFX, and TPV Camera controls.

## What This Add-on Gives You
- **One-Click Bilingual Installer (`Install_F5_Overlay.bat`):**
  - Choose **[1] English** or **[2] 简体中文** (configures the F5 overlay language via `language.txt`; also auto-detects Windows locale if installed manually).
  - Auto-detects your Steam *Kingdom Come: Deliverance II* directory and verifies that `God's Redemption (Core)` and `Cheat` are installed.
  - **Automatic TPV Camera Bridge (`v1.0.1`):** If [Proper Third Person View (TPV Camera)](https://www.nexusmods.com/kingdomcomedeliverance2/mods/3263) is installed, safely backs up your `KCD2_TPVCamera.ini` (`.godmod_bak`) and wires the non-destructive bridge keys (`F13`/`F14`/`F15`/`F16`/`End`) without touching your existing toggle key — so the F5 overlay's Third-Person buttons, mouse-wheel zoom, and Free-Look Orbit all work out of the box!
  - Auto-generates and copies the exact Steam Launch Option straight to your clipboard.
- **Full 5-Tab F5 Overlay:** Toggle God's Redemption, Lightning Slash, Sword Qi, Superman Mode, 360° Spin, skirmish spawners, plus quick buttons for Othiden's [Cheat](https://www.nexusmods.com/kingdomcomedeliverance2/mods/114) commands without typing in the console.
- **15 Custom 3D Spatial WAV Sound Effects:** Watches local `kcd.log` for `[KCD2_SFX]` events and plays camera-relative 3D spatial audio in real time.
- **Zero network activity:** Completely offline; reads local game logs only.

## Quick Setup (2 Minutes End-to-End)
1. **Install Core Mods from Nexus Mods first:**
   - Required: [Cheat](https://www.nexusmods.com/kingdomcomedeliverance2/mods/114) by Othiden
   - Core Mod: [God's Redemption (Core - Vortex Ready)](https://www.nexusmods.com/kingdomcomedeliverance2/mods/4176)
   - Strongly Recommended (Optional): [Proper Third Person View (TPV Camera)](https://www.nexusmods.com/kingdomcomedeliverance2/mods/3263)
2. **Download the latest release ZIP from [Releases](../../releases/latest):**
   - Download **`GodsRedemption_v1.0.1_Optional_F5_UI_and_SFX.zip`**
3. **Extract & Run `Install_F5_Overlay.bat`:**
   - Pick **`[1] English`** (or **`[2] 简体中文`**) and press **Enter** to confirm your auto-detected KCD2 folder.
   - The installer automatically wires TPV Camera bridge keys (if installed) and copies your tailored **Steam Launch Option** to the clipboard (also saved in `<GameFolder>\Steam_Launch_Option.txt`).
4. **Paste into Steam Launch Options:**
   - Steam Library → Right-click *Kingdom Come: Deliverance II* → Properties → General → Launch Options → **Ctrl+V**.
   - *(Tip: Set display mode to **Borderless Windowed** so F5 renders over the game.)*

## Controls
- **F5** — Open / hide the overlay panel (Tab 5 **God & Fun** for powers; Tab 2 for Third-Person toggle)
- **Hold Q (>= 0.32s)** — Summon Judgment apparition & fire holy beam (Tap Q & E stay 100% vanilla)
- **Mouse Wheel (in TPV)** — Smooth camera zoom in / out
- **End (in TPV)** — Toggle Free-Look Orbit camera

## Uninstallation
Run **`Uninstall_F5_Overlay.bat`** — removes `Mods\cheat-ui\` and launch helper files, and automatically restores your original `KCD2_TPVCamera.ini` from backup (never touches your Core mod, `Cheat`, or `TPV Camera`).

## Build From Source (Windows 10/11)
No Visual Studio or external dependencies required — compiles directly using Windows' built-in `.NET Framework 4.x` compiler:

```bat
C:\Windows\Microsoft.NET\Framework644.0.30319\csc.exe /target:winexe /optimize+ ^
  /r:PresentationCore.dll /r:PresentationFramework.dll /r:WindowsBase.dll ^
  /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  /out:KCD2_Trainer_UI.exe KCD2_Trainer_UI.cs
```

## License
MIT License — see [LICENSE](LICENSE).
