# Antigravity Welcome Boot Animation Template

A lightweight, customizable **Antigravity boot animation template** featuring Apple *"hello"*-style rainbow script typography that smoothly reveals and transitions into the official **Google Antigravity** emblem — with **zero background residency** and **zero client file modification**.

一款轻量、可自由定制文字的 **Antigravity 开机欢迎动画模板**：纯黑背景 + 彩虹手写体平缓缓现，最终收束为 Google Antigravity 官方四色标志；**不修改客户端本体**、**零后台常驻**。

---

## ✨ Features / 特性

- **Customize `welcome <anything>` in 1 line / 一行修改欢迎语**：Edit `config.ini` (`text=welcome YourName`) — takes effect immediately without recompiling.
- **Pure Native Windows WPF (`16.5 KB`) / 纯原生硬件加速**：Compiled from `AntigravityBoot.cs` using Windows' built-in `.NET Framework 4.x` (`csc.exe`). No Electron, no extra Edge/Chromium processes, no tray daemon, and `0%` CPU/RAM usage after launch.
- **Authentic Vector Mark / 真实矢量标志**：Uses the official Google Antigravity path with smooth outline light-draw and layered 4-color radial gradients.
- **Interactive Web Edition Included / 附带网页预览版**：Open `index.html` in any browser (supports `?text=welcome+YourName`, live text editing, font switching, and `H` to hide HUD).
- **Non-Invasive & Reversible / 无侵入可一键还原**：Wraps your desktop shortcut cleanly with automatic `.lnk.bak` backup and `restore.ps1`.

---

## 🚀 Quick Start (Windows 10/11)

### 1. Clone or Download Template
```bash
git clone https://github.com/1348208567xzy/antigravity-welcome-boot.git
cd antigravity-welcome-boot
```

### 2. Customize Your Welcome Text
Open **`config.ini`** and change `text=` to anything you want:
```ini
text=welcome YourName
font=Segoe Script
fontSize=96
durationMs=4100
```
*(Supports any installed Windows font such as `Segoe Script`, `Freestyle Script`, `Brush Script MT`, etc.)*

### 3. One-Click Build & Bind Desktop Shortcut
Run in PowerShell:
```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1
```
Or pass your custom text directly:
```powershell
powershell -ExecutionPolicy Bypass -File .\setup.ps1 -WelcomeText "welcome Alex"
```
This will:
1. Compile `AntigravityBoot.exe` locally using Windows built-in `csc.exe` (no Visual Studio or SDK required).
2. Back up your existing desktop `Antigravity*.lnk` shortcut to `Antigravity_original.lnk.bak`.
3. Point your desktop shortcut to `AntigravityBoot.exe` while keeping the official icon.

> Click anywhere or press `Esc` / `Space` during the boot animation to skip immediately.

---

## 🌐 Web Preview / 网页版模板

Open `index.html` directly in your browser, or pass a URL parameter:
```text
index.html?text=welcome%20YourName
```
- Press `Space` to replay
- Press `H` to hide/show the bottom customization bar

---

## 🔧 Advanced Target Configuration (Optional)

If you use a custom wrapper/localization launcher instead of standard `Antigravity.exe`, create a gitignored `config.local.ini` (or edit `config.ini`):
```ini
text=welcome range
targetExe=%SystemRoot%\System32\conhost.exe
targetArgs=--headless "%USERPROFILE%\path\to\launcher.exe" --app --nogui
targetWorkDir=%USERPROFILE%\path\to
```

---

## ♻️ Restore Original Shortcut / 一键还原

To revert your desktop shortcut back to the original target:
```powershell
powershell -ExecutionPolicy Bypass -File .\restore.ps1
```

---

## 📄 License

[MIT](./LICENSE)
