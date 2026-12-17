@echo off
chcp 65001 >nul
title KCD2 God's Redemption - F5 Overlay Uninstaller
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0installer\uninstall_ui.ps1"
echo.
pause
