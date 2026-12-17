param(
    [string]$GameDir = "",
    [string]$Lang = "",
    [switch]$Quiet
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($Lang)) {
    if ($Quiet) { $Lang = "en" }
    else {
        Write-Host "  [1] English (Default)   [2] 简体中文" -ForegroundColor Green
        $pick = Read-Host "  Select Language / 选择语言 [1]"
        if ($pick.Trim() -eq "2") { $Lang = "zh" } else { $Lang = "en" }
    }
}
$IsEn = ($Lang.Trim().ToLowerInvariant() -ne "zh")
function Msg([string]$en, [string]$zh) { if ($IsEn) { return $en } else { return $zh } }

function Test-Kcd2Dir([string]$dir) {
    if ([string]::IsNullOrWhiteSpace($dir)) { return $false }
    return (Test-Path -LiteralPath (Join-Path $dir "Bin\Win64MasterMasterSteamPGO\WHGame.dll"))
}

function Find-Kcd2Dir() {
    foreach ($regPath in @("HKCU:\Software\Valve\Steam", "HKLM:\SOFTWARE\WOW6432Node\Valve\Steam")) {
        try {
            $sr = (Get-ItemProperty -Path $regPath -ErrorAction SilentlyContinue).SteamPath
            if ($sr) {
                $sr = $sr -replace '/', '\'
                $c = Join-Path $sr "steamapps\common\KingdomComeDeliverance2"
                if (Test-Kcd2Dir $c) { return $c }
                $vdf = Join-Path $sr "steamapps\libraryfolders.vdf"
                if (Test-Path -LiteralPath $vdf) {
                    foreach ($line in (Get-Content -LiteralPath $vdf -ErrorAction SilentlyContinue)) {
                        if ($line -match '"path"\s+"([^"]+)"') {
                            $lib = $Matches[1] -replace '\\\\', '\'
                            $c2 = Join-Path $lib "steamapps\common\KingdomComeDeliverance2"
                            if (Test-Kcd2Dir $c2) { return $c2 }
                        }
                    }
                }
            }
        } catch {}
    }
    foreach ($drv in [System.IO.DriveInfo]::GetDrives()) {
        if ($drv.DriveType -eq 'Fixed' -and $drv.IsReady) {
            $c = Join-Path $drv.RootDirectory.FullName "SteamLibrary\steamapps\common\KingdomComeDeliverance2"
            if (Test-Kcd2Dir $c) { return $c }
        }
    }
    return ""
}

if ([string]::IsNullOrWhiteSpace($GameDir)) {
    $GameDir = Find-Kcd2Dir
    if (-not $Quiet) {
        if ($GameDir) {
            Write-Host ((Msg "Detected game folder: " "检测到游戏目录：") + $GameDir) -ForegroundColor Green
            $ans = Read-Host (Msg "Press [Enter] to uninstall F5 overlay, or paste another path" "按 [回车] 确认卸载 F5 面板，或粘贴其他路径")
            if (-not [string]::IsNullOrWhiteSpace($ans)) { $GameDir = $ans.Trim('"').Trim() }
        } else {
            $GameDir = (Read-Host (Msg "Enter KingdomComeDeliverance2 root path" "请输入 KingdomComeDeliverance2 游戏根目录路径")).Trim('"').Trim()
        }
    }
}

if (-not (Test-Kcd2Dir $GameDir)) {
    Write-Host ((Msg "[ERROR] Invalid game folder: " "[错误] 无效的游戏目录：") + $GameDir) -ForegroundColor Red
    exit 1
}

Stop-Process -Name "KCD2_Trainer_UI" -Force -ErrorAction SilentlyContinue

$dstUi = Join-Path $GameDir "Mods\cheat-ui"
if (Test-Path -LiteralPath $dstUi) {
    Remove-Item -LiteralPath $dstUi -Recurse -Force
    Write-Host ("  - " + (Msg "Removed Mods\cheat-ui" "已移除 Mods\cheat-ui")) -ForegroundColor Yellow
}

$BinDest = Join-Path $GameDir "Bin\Win64MasterMasterSteamPGO"
$tpvIniPath = Join-Path $BinDest "KCD2_TPVCamera.ini"
$tpvBakPath = Join-Path $BinDest "KCD2_TPVCamera.ini.godmod_bak"
if (Test-Path -LiteralPath $tpvBakPath) {
    Copy-Item -LiteralPath $tpvBakPath -Destination $tpvIniPath -Force
    Remove-Item -LiteralPath $tpvBakPath -Force
    Write-Host ("  - " + (Msg "Restored original KCD2_TPVCamera.ini from backup" "已从备份还原原始 KCD2_TPVCamera.ini")) -ForegroundColor Yellow
}

foreach ($extra in @("Steam_Launch_Option.txt", "Launch_F5_Trainer.bat", "Steam启动项_复制粘贴到Steam属性.txt", "启动F5修改器面板.bat")) {
    $p = Join-Path $GameDir $extra
    if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Force }
}

Write-Host (Msg "[Done] F5 Overlay uninstalled cleanly. Your Core mod, Cheat & TPV Camera were untouched." "[完成] F5 面板已卸载（核心主包、Cheat 与 TPV Camera 未受影响）。") -ForegroundColor Green
Write-Host (Msg "Remember to change Steam Launch Options back to -devmode (or clear it)." "请记得将 Steam 启动项改回 -devmode 或清空。") -ForegroundColor Gray
exit 0
