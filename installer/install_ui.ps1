param(
    [string]$GameDir = "",
    [string]$Lang = "",
    [switch]$Quiet
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$PkgRoot   = Split-Path -Parent $ScriptDir
$SrcUiDir  = Join-Path $PkgRoot "cheat-ui"

if ([string]::IsNullOrWhiteSpace($Lang)) {
    if ($Quiet) {
        $Lang = "en"
    } else {
        Write-Host "============================================================" -ForegroundColor Cyan
        Write-Host "  KCD2: God's Redemption - F5 Overlay & 3D SFX Installer (v1.0.1)" -ForegroundColor Yellow
        Write-Host "  天国：拯救2 · 上帝降临MOD - F5面板与3D音效一键安装程序 (v1.0.1)" -ForegroundColor Yellow
        Write-Host "============================================================" -ForegroundColor Cyan
        Write-Host ""
        Write-Host "  Select Language / 请选择安装与 F5 面板语言:" -ForegroundColor White
        Write-Host "    [1] English (Default)" -ForegroundColor Green
        Write-Host "    [2] 简体中文 (Chinese)" -ForegroundColor Green
        Write-Host ""
        $pick = Read-Host "  Enter 1 or 2 [Default: 1]"
        if ($pick.Trim() -eq "2") { $Lang = "zh" } else { $Lang = "en" }
    }
}
$IsEn = ($Lang.Trim().ToLowerInvariant() -ne "zh")

function Msg([string]$en, [string]$zh) {
    if ($IsEn) { return $en } else { return $zh }
}

function Write-Banner([string]$text) {
    Write-Host ""
    Write-Host "============================================================" -ForegroundColor Cyan
    Write-Host "  $text" -ForegroundColor Yellow
    Write-Host "============================================================" -ForegroundColor Cyan
}

function Test-Kcd2Dir([string]$dir) {
    if ([string]::IsNullOrWhiteSpace($dir)) { return $false }
    return (Test-Path -LiteralPath (Join-Path $dir "Bin\Win64MasterMasterSteamPGO\WHGame.dll"))
}

function Find-Kcd2Dir() {
    $candidates = New-Object System.Collections.Generic.List[string]
    $steamRoots = @()
    foreach ($regPath in @(
        "HKCU:\Software\Valve\Steam",
        "HKLM:\SOFTWARE\WOW6432Node\Valve\Steam",
        "HKLM:\SOFTWARE\Valve\Steam"
    )) {
        try {
            $p = (Get-ItemProperty -Path $regPath -ErrorAction SilentlyContinue).SteamPath
            if ($p) { $steamRoots += ($p -replace '/', '\') }
            $p2 = (Get-ItemProperty -Path $regPath -ErrorAction SilentlyContinue).InstallPath
            if ($p2) { $steamRoots += ($p2 -replace '/', '\') }
        } catch {}
    }
    foreach ($sr in ($steamRoots | Select-Object -Unique)) {
        $candidates.Add((Join-Path $sr "steamapps\common\KingdomComeDeliverance2"))
        $vdf = Join-Path $sr "steamapps\libraryfolders.vdf"
        if (Test-Path -LiteralPath $vdf) {
            try {
                foreach ($line in (Get-Content -LiteralPath $vdf -ErrorAction SilentlyContinue)) {
                    if ($line -match '"path"\s+"([^"]+)"') {
                        $lib = $Matches[1] -replace '\\\\', '\'
                        $candidates.Add((Join-Path $lib "steamapps\common\KingdomComeDeliverance2"))
                    }
                }
            } catch {}
        }
    }
    foreach ($drv in [System.IO.DriveInfo]::GetDrives()) {
        if ($drv.DriveType -eq 'Fixed' -and $drv.IsReady) {
            $root = $drv.RootDirectory.FullName
            $candidates.Add((Join-Path $root "SteamLibrary\steamapps\common\KingdomComeDeliverance2"))
            $candidates.Add((Join-Path $root "Steam\steamapps\common\KingdomComeDeliverance2"))
            $candidates.Add((Join-Path $root "Program Files (x86)\Steam\steamapps\common\KingdomComeDeliverance2"))
            $candidates.Add((Join-Path $root "Games\KingdomComeDeliverance2"))
        }
    }
    foreach ($c in ($candidates | Select-Object -Unique)) {
        if (Test-Kcd2Dir $c) { return $c }
    }
    return ""
}

function Browse-FolderDialog([string]$desc) {
    Add-Type -AssemblyName System.Windows.Forms | Out-Null
    $dlg = New-Object System.Windows.Forms.FolderBrowserDialog
    $dlg.Description = $desc
    $dlg.ShowNewFolderButton = $false
    if ($dlg.ShowDialog() -eq [System.Windows.Forms.DialogResult]::OK) {
        return $dlg.SelectedPath
    }
    return ""
}

function Ensure-IniKeyToken([string[]]$lines, [string]$keyName, [string]$token) {
    $changed = $false
    $found = $false
    $pattern = '^\s*' + [regex]::Escape($keyName) + '\s*=\s*(.*)$'
    for ($i = 0; $i -lt $lines.Length; $i++) {
        $ln = $lines[$i]
        if ($ln.TrimStart().StartsWith(";") -or $ln.TrimStart().StartsWith("#")) { continue }
        if ($ln -match $pattern) {
            $found = $true
            $val = $Matches[1].Trim()
            $parts = @()
            if (-not [string]::IsNullOrWhiteSpace($val)) {
                $parts = @($val -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ -ne "" })
            }
            $hasToken = $false
            foreach ($p in $parts) {
                if ($p.Equals($token, [System.StringComparison]::OrdinalIgnoreCase)) {
                    $hasToken = $true
                    break
                }
            }
            if (-not $hasToken) {
                if ($parts.Count -eq 0) {
                    $lines[$i] = "$keyName = $token"
                } else {
                    $lines[$i] = "$keyName = $token," + ($parts -join ",")
                }
                $changed = $true
            }
            break
        }
    }
    return @{ Lines = $lines; Changed = $changed; Found = $found }
}

Write-Banner (Msg "God's Redemption - F5 Overlay & 3D SFX Installer v1.0.1 (English)" "上帝降临 MOD - F5 悬浮面板与 3D 音效安装程序 v1.0.1 (简体中文)")
Write-Host ""

if (-not (Test-Path -LiteralPath (Join-Path $SrcUiDir "KCD2_Trainer_UI.exe"))) {
    Write-Host (Msg "[ERROR] Incomplete archive: 'cheat-ui\KCD2_Trainer_UI.exe' not found! Please extract the entire ZIP first." "[错误] 安装包不完整：未找到 cheat-ui\KCD2_Trainer_UI.exe！请先完整解压整个 ZIP 再运行。") -ForegroundColor Red
    exit 1
}

if (-not $Quiet) {
    $running = Get-Process -Name "KingdomCome","KCD2_Trainer_UI" -ErrorAction SilentlyContinue
    if ($running) {
        Write-Host (Msg "[WARN] KingdomCome.exe or KCD2_Trainer_UI.exe is currently running." "[提示] 检测到游戏或 F5 面板正在运行。") -ForegroundColor Yellow
        $ans = Read-Host (Msg "Type Y to close KCD2_Trainer_UI and continue, or Ctrl+C to cancel" "输入 Y 自动关闭 F5 面板并继续，或按 Ctrl+C 退出")
        if ($ans -match '^[Yy]') {
            Stop-Process -Name "KCD2_Trainer_UI" -Force -ErrorAction SilentlyContinue
            Start-Sleep -Milliseconds 500
        }
        if (Get-Process -Name "KingdomCome" -ErrorAction SilentlyContinue) {
            Write-Host (Msg "[ERROR] Please close KingdomCome.exe before installing." "[错误] 请先退出游戏后再安装。") -ForegroundColor Red
            exit 1
        }
    }
}

if ([string]::IsNullOrWhiteSpace($GameDir)) {
    $detected = Find-Kcd2Dir
    if ($detected) {
        Write-Host (Msg "[Auto-Detected] KCD2 game directory:" "[自动识别] 检测到游戏根目录：") -ForegroundColor Green
        Write-Host "  $detected" -ForegroundColor White
        if ($Quiet) {
            $GameDir = $detected
        } else {
            Write-Host ""
            $inputPath = Read-Host (Msg "Press [Enter] to install here, type B to browse, or paste another path" "直接按 [回车] 确认安装，输入 B 弹出文件夹选择框，或粘贴其他路径")
            if ([string]::IsNullOrWhiteSpace($inputPath)) {
                $GameDir = $detected
            } elseif ($inputPath -match '^[Bb]$') {
                $GameDir = Browse-FolderDialog (Msg "Select your KingdomComeDeliverance2 root folder (contains Bin and Data)" "请选择 KingdomComeDeliverance2 游戏根目录（包含 Bin 和 Data 文件夹）")
            } else {
                $GameDir = $inputPath.Trim('"').Trim()
            }
        }
    } else {
        Write-Host (Msg "[Info] Could not auto-detect KCD2 folder. Please select it manually." "[提示] 未自动定位到游戏目录，请手动选择 KingdomComeDeliverance2 根目录。") -ForegroundColor Yellow
        if (-not $Quiet) {
            $GameDir = Browse-FolderDialog (Msg "Select your KingdomComeDeliverance2 root folder (contains Bin and Data)" "请选择 KingdomComeDeliverance2 游戏根目录（包含 Bin 和 Data 文件夹）")
            if ([string]::IsNullOrWhiteSpace($GameDir)) {
                $GameDir = (Read-Host (Msg "Or paste the game folder path" "或直接粘贴游戏根目录路径")).Trim('"').Trim()
            }
        }
    }
}

if (-not (Test-Kcd2Dir $GameDir)) {
    Write-Host (Msg "[ERROR] Invalid game directory: $GameDir" "[错误] 无效的游戏目录：$GameDir") -ForegroundColor Red
    Write-Host (Msg "        Expected Bin\Win64MasterMasterSteamPGO\WHGame.dll inside this folder." "       请确保目录内包含 Bin\Win64MasterMasterSteamPGO\WHGame.dll") -ForegroundColor Red
    exit 1
}

$ModsDest = Join-Path $GameDir "Mods"
$BinDest  = Join-Path $GameDir "Bin\Win64MasterMasterSteamPGO"
if (-not (Test-Path -LiteralPath $ModsDest)) { New-Item -ItemType Directory -Path $ModsDest -Force | Out-Null }

Write-Host ""
Write-Host (Msg "[1/5] Checking Core Mod & Prerequisites..." "[1/5] 正在检测核心主包与前置模组...") -ForegroundColor Cyan

$hasCore1 = (Test-Path -LiteralPath (Join-Path $ModsDest "cheat-superman\data\cheat-superman.pak"))
$hasCore2 = (Test-Path -LiteralPath (Join-Path $ModsDest "redemption-review\data\redemption-review.pak"))
if ($hasCore1 -and $hasCore2) {
    Write-Host ("  [OK] " + (Msg "God's Redemption Core PAKs detected." "已检测到上帝降临核心主包 (cheat-superman + redemption-review)。")) -ForegroundColor Green
} else {
    Write-Host ("  [WARN] " + (Msg "God's Redemption Core PAKs NOT detected in Mods\!" "未在 Mods\ 目录检测到上帝降临核心主包！")) -ForegroundColor Yellow
    Write-Host ("         " + (Msg "Download Core Mod (Vortex/Manual): https://www.nexusmods.com/kingdomcomedeliverance2/mods/4176" "请先安装核心主包：https://www.nexusmods.com/kingdomcomedeliverance2/mods/4176")) -ForegroundColor Yellow
}

$hasCheat = (Test-Path -LiteralPath (Join-Path $ModsDest "cheat\data\cheat.pak"))
if ($hasCheat) {
    Write-Host ("  [OK] " + (Msg "Required 'Cheat' mod detected." "已检测到必需前置模组 Cheat。")) -ForegroundColor Green
} else {
    Write-Host ("  [WARN] " + (Msg "Required 'Cheat' mod NOT found (Mods\cheat\data\cheat.pak)!" "未检测到必需前置模组 Cheat！")) -ForegroundColor Yellow
    Write-Host ("         " + (Msg "Install from Nexus: https://www.nexusmods.com/kingdomcomedeliverance2/mods/114" "请从 N 网下载安装：https://www.nexusmods.com/kingdomcomedeliverance2/mods/114")) -ForegroundColor Yellow
}

$tpvIniPath = Join-Path $BinDest "KCD2_TPVCamera.ini"
$hasTpv = (Test-Path -LiteralPath (Join-Path $BinDest "KCD2_TPVCamera.asi"))
if ($hasTpv) {
    Write-Host ("  [OK] " + (Msg "Recommended 'TPV Camera' detected!" "已检测到推荐第三人称插件 TPV Camera！")) -ForegroundColor Green
} else {
    Write-Host ("  [INFO] " + (Msg "Optional 'TPV Camera' not detected (first-person still works; TPV recommended)." "未检测到可选第三人称插件 TPV Camera（第一人称也可运行，装了效果更佳）。")) -ForegroundColor Gray
    Write-Host ("         " + (Msg "Recommended: https://www.nexusmods.com/kingdomcomedeliverance2/mods/3263" "推荐下载：https://www.nexusmods.com/kingdomcomedeliverance2/mods/3263")) -ForegroundColor Gray
}

Write-Host ""
Write-Host (Msg "[2/5] Installing F5 Overlay & 15 Spatial WAV Sound Effects..." "[2/5] 正在安装 F5 悬浮面板与 15 条 3D 空间音效...") -ForegroundColor Cyan

$DstUiDir = Join-Path $ModsDest "cheat-ui"
if (Test-Path -LiteralPath $DstUiDir) {
    Remove-Item -LiteralPath $DstUiDir -Recurse -Force
}
Copy-Item -LiteralPath $SrcUiDir -Destination $DstUiDir -Recurse -Force

$LangFile = Join-Path $DstUiDir "language.txt"
[System.IO.File]::WriteAllText($LangFile, $(if ($IsEn) { "en" } else { "zh" }), (New-Object System.Text.UTF8Encoding($false)))
Write-Host ("  + " + (Msg "Installed Mods\cheat-ui" "已安装 Mods\cheat-ui")) -ForegroundColor Green
Write-Host ("  + " + (Msg "F5 Overlay language set to: English (language.txt)" "F5 面板语言已设置为：简体中文 (language.txt)")) -ForegroundColor Green

Write-Host ""
Write-Host (Msg "[3/5] Configuring TPV Camera Bridge Keys (F5 Buttons + Wheel Zoom + Orbit)..." "[3/5] 正在配置第三人称相机联动热键（F5切视角 + 滚轮调距 + 自由环绕）...") -ForegroundColor Cyan

if (Test-Path -LiteralPath $tpvIniPath) {
    $tpvBakPath = Join-Path $BinDest "KCD2_TPVCamera.ini.godmod_bak"
    $rawLines = [System.IO.File]::ReadAllLines($tpvIniPath, [System.Text.Encoding]::UTF8)
    $anyChanged = $false
    $bindings = @(
        @{ Key = "ForceTPVKey";    Token = "F13" },
        @{ Key = "ForceFPVKey";    Token = "F14" },
        @{ Key = "ZoomInKey";      Token = "F15" },
        @{ Key = "ZoomOutKey";     Token = "F16" },
        @{ Key = "OrbitToggleKey"; Token = "End" }
    )
    foreach ($b in $bindings) {
        $res = Ensure-IniKeyToken -lines $rawLines -keyName $b.Key -token $b.Token
        $rawLines = $res.Lines
        if ($res.Changed) { $anyChanged = $true }
    }
    if ($anyChanged) {
        if (-not (Test-Path -LiteralPath $tpvBakPath)) {
            Copy-Item -LiteralPath $tpvIniPath -Destination $tpvBakPath -Force
            Write-Host ("  + " + (Msg "Backed up original KCD2_TPVCamera.ini -> KCD2_TPVCamera.ini.godmod_bak" "已备份原配置 KCD2_TPVCamera.ini -> KCD2_TPVCamera.ini.godmod_bak")) -ForegroundColor Gray
        }
        [System.IO.File]::WriteAllLines($tpvIniPath, $rawLines, (New-Object System.Text.UTF8Encoding($false)))
        Write-Host ("  + " + (Msg "Wired F13/F14 (F5 TPV buttons), F15/F16 (scroll wheel zoom) & End (orbit) into KCD2_TPVCamera.ini (your existing keys kept intact!)" "已无损补全 KCD2_TPVCamera.ini 联动热键 (F13/F14/F15/F16/End)，原有按键完整保留！")) -ForegroundColor Green
    } else {
        Write-Host ("  = " + (Msg "KCD2_TPVCamera.ini already has F13/F14/F15/F16/End bridge keys configured." "KCD2_TPVCamera.ini 已包含完整联动热键，无需修改。")) -ForegroundColor Green
    }
} else {
    Write-Host ("  - " + (Msg "KCD2_TPVCamera.ini not found (skipped; re-run Install_F5_Overlay.bat later if you install TPV Camera)." "未找到 KCD2_TPVCamera.ini，已跳过（以后若安装第三人称相机，重新双击本脚本即可自动配置联动）。")) -ForegroundColor Gray
}

Write-Host ""
Write-Host (Msg "[4/5] Generating Steam Launch Option & Copying to Clipboard..." "[4/5] 正在生成专属 Steam 启动项并复制到剪贴板...") -ForegroundColor Cyan

$TrainerExe = Join-Path $DstUiDir "KCD2_Trainer_UI.exe"
$SteamLaunchArg = "`"$TrainerExe`" --launch %command% -devmode"

if ($IsEn) {
    $SteamTxtPath = Join-Path $GameDir "Steam_Launch_Option.txt"
    $steamNote = @"
============================================================
  KCD2: God's Redemption - Steam Launch Option
============================================================

Copy the entire line below (including quotes) and paste it into:
  Steam Library -> Right-click Kingdom Come: Deliverance II
  -> Properties -> General -> Launch Options

$SteamLaunchArg

Why is this needed?
  1) -devmode enables in-game console commands for Cheat & God's Redemption.
  2) --launch starts KCD2_Trainer_UI.exe silently when you click Play in Steam
     (F5 overlay, 15 3D spatial WAV SFX, TPV scroll zoom & beam recoil shake)
     and exits automatically when you close the game.
Tip: Set KCD2 display mode to Borderless Windowed so F5 draws over the game.
"@
    $ManualBatPath = Join-Path $GameDir "Launch_F5_Trainer.bat"
} else {
    $SteamTxtPath = Join-Path $GameDir "Steam启动项_复制粘贴到Steam属性.txt"
    $steamNote = @"
============================================================
  天国：拯救2 · 上帝降临MOD —— Steam 启动项
============================================================

请把下面这一整行（包含双引号）完整复制，粘贴到：
  Steam 库 -> 右键《天国：拯救2》-> 属性 -> 通用 -> 启动选项

$SteamLaunchArg

说明：
  1) -devmode 开启游戏控制台命令；
  2) --launch 在点击 Steam 开始游戏时自动静默启动 F5 面板与 3D 音效后台，
     退出游戏时自动关闭。建议游戏内显示模式设为“无边框窗口”。
"@
    $ManualBatPath = Join-Path $GameDir "启动F5修改器面板.bat"
}

Set-Content -LiteralPath $SteamTxtPath -Value $steamNote -Encoding UTF8
$manualBat = "@echo off`r`nstart `"`" `"$TrainerExe`"`r`n"
[System.IO.File]::WriteAllText($ManualBatPath, $manualBat, (New-Object System.Text.UTF8Encoding($false)))

$copiedOk = $false
if (-not $Quiet) {
    try {
        Add-Type -AssemblyName System.Windows.Forms -ErrorAction Stop
        [System.Windows.Forms.Clipboard]::SetText($SteamLaunchArg)
        if ([System.Windows.Forms.Clipboard]::GetText() -eq $SteamLaunchArg) { $copiedOk = $true }
    } catch {}
    if (-not $copiedOk) {
        try {
            $psi = New-Object System.Diagnostics.ProcessStartInfo
            $psi.FileName = "clip.exe"
            $psi.RedirectStandardInput = $true
            $psi.UseShellExecute = $false
            $psi.CreateNoWindow = $true
            $p = [System.Diagnostics.Process]::Start($psi)
            $p.StandardInput.Write($SteamLaunchArg)
            $p.StandardInput.Close()
            $p.WaitForExit(3000) | Out-Null
            if ($p.ExitCode -eq 0) { $copiedOk = $true }
        } catch {}
    }
    if ($copiedOk) {
        Write-Host ("  + " + (Msg "Steam Launch Option copied to clipboard (verified)!" "专属 Steam 启动项已自动复制到剪贴板（已验证）！")) -ForegroundColor Green
    } else {
        Write-Host ("  ! " + (Msg "Could not write clipboard; copy from Steam_Launch_Option.txt" "未能写入剪贴板，请从下方或说明文件手动复制")) -ForegroundColor Yellow
    }
}
Write-Host ("  + " + (Msg "Saved to: $SteamTxtPath" "已生成：$SteamTxtPath")) -ForegroundColor Green

Write-Host ""
Write-Host (Msg "[5/5] Verifying 17-point Overlay & SFX Integrity..." "[5/5] 正在校验 17 项面板与音效文件完整性...") -ForegroundColor Cyan

$requiredFiles = @(
    "Mods\cheat-ui\KCD2_Trainer_UI.exe",
    "Mods\cheat-ui\language.txt",
    "Mods\cheat-ui\sfx\holy_ascend.wav",
    "Mods\cheat-ui\sfx\holy_beam.wav",
    "Mods\cheat-ui\sfx\holy_contact.wav",
    "Mods\cheat-ui\sfx\holy_drop.wav",
    "Mods\cheat-ui\sfx\holy_impact.wav",
    "Mods\cheat-ui\sfx\holy_lift.wav",
    "Mods\cheat-ui\sfx\holy_receive.wav",
    "Mods\cheat-ui\sfx\holy_release.wav",
    "Mods\cheat-ui\sfx\holy_seal.wav",
    "Mods\cheat-ui\sfx\holy_wave.wav",
    "Mods\cheat-ui\sfx\holy_wrath.wav",
    "Mods\cheat-ui\sfx\lightning_cloud.wav",
    "Mods\cheat-ui\sfx\lightning_execute.wav",
    "Mods\cheat-ui\sfx\lightning_hit.wav",
    "Mods\cheat-ui\sfx\lightning_slash.wav"
)

$missing = @()
foreach ($rel in $requiredFiles) {
    $fp = Join-Path $GameDir $rel
    if (-not (Test-Path -LiteralPath $fp) -or (Get-Item -LiteralPath $fp).Length -le 0) {
        $missing += $rel
    }
}
if ($missing.Count -gt 0) {
    Write-Host (Msg "[FAILED] Missing files:" "[校验失败] 缺少以下文件：") -ForegroundColor Red
    foreach ($m in $missing) { Write-Host "  - $m" -ForegroundColor Red }
    exit 1
}

Write-Host ("  [OK] " + (Msg "All $($requiredFiles.Count)/$($requiredFiles.Count) overlay & spatial SFX files verified!" "全部 $($requiredFiles.Count)/$($requiredFiles.Count) 项面板与空间音效文件校验通过！")) -ForegroundColor Green

Write-Banner (Msg "Done! One Final Step (5 sec)" "安装完成！最后只需 1 步（5秒）即可开玩")
Write-Host (Msg "Open Steam -> Right-click KCD2 -> Properties -> Launch Options -> Paste (Ctrl+V):" "请打开 Steam -> 右键《天国：拯救2》-> 属性 -> 通用 -> 启动选项，直接 Ctrl+V 粘贴：") -ForegroundColor Yellow
Write-Host ""
Write-Host "  $SteamLaunchArg" -ForegroundColor White
Write-Host ""
Write-Host (Msg "Controls: Press F5 in-game (Borderless Windowed) -> Tab 5 [God & Fun] -> God's Redemption ON -> Hold Q!" "操作：进游戏按 F5（建议无边框窗口）→ 第 5 页【趣味玩法】开启上帝救赎 → 长按 Q 放圣光！") -ForegroundColor Cyan
exit 0
