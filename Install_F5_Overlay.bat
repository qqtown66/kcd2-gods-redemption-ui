@echo off
chcp 65001 >nul
title KCD2 God's Redemption - F5 Overlay & 3D SFX Installer (v1.0.1)
powershell -STA -NoProfile -ExecutionPolicy Bypass -File "%~dp0installer\install_ui.ps1"
echo.
pause
