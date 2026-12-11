# Run Living Expenses Tracker in VS Code — Mac and Windows

A complete step-by-step guide: install everything, open the project in **VS Code**, and run the
app on the **Android Studio emulator**.

| Your computer | Follow | Can run |
|---|---|---|
| **Mac** (Apple Silicon M1–M5) | [Part A — Mac](#part-a--mac) | Android emulator ✅ · iPhone simulator ✅ (optional) |
| **Windows** 10 or 11 (64-bit) | [Part B — Windows](#part-b--windows) | Android emulator ✅ · iPhone ❌ (Apple only allows iPhone builds on a Mac) |

Then everyone continues with [Part C — Try the app](#part-c--try-the-app),
[Part D — Everyday commands](#part-d--everyday-commands) and
[Part E — Troubleshooting](#part-e--troubleshooting).

Allow **1–2 hours** the first time, mostly for downloads. After that, running the app takes
one command.

---

## Part A — Mac

### A1. Check your Mac

| Check | How | Need |
|---|---|---|
| Chip | Apple menu → **About This Mac** | Apple M1–M5 |
| Disk space | **System Settings → General → Storage** | 30 GB free (about 60 GB if you add Xcode) |
| Memory | About This Mac | 16 GB recommended |

**Opening Terminal:** press **Cmd + Space**, type **Terminal**, press **Enter**. To "run" a
command, paste it and press **Enter**.

### A2. Install the .NET 11 SDK
1. Go to <https://dotnet.microsoft.com/download/dotnet/11.0>. In the **SDK** table, under
   **macOS**, click **Arm64**.
2. Open the `.pkg` file and follow the installer.
3. Close Terminal, open it again, then run:
   ```bash
   dotnet --version          # ✅ starts with 11.
   ```

### A3. Install the .NET MAUI workloads
```bash
sudo dotnet workload install maui-android maui-ios
dotnet workload list         # ✅ shows maui-android and maui-ios
```
Type your Mac password when asked. Nothing appears while you type, which is normal.
Use `sudo` **only** for `dotnet workload` commands.

### A4. Install Android Studio
1. Go to <https://developer.android.com/studio> → **Download** → choose **Mac with Apple chip**
   (the file ends in `mac_arm.dmg`).
2. Drag **Android Studio** into **Applications**, open it, and choose the **Standard** setup.

### A5. Install the Android tools
In Android Studio, open **More Actions → SDK Manager**:
- **SDK Platforms:** tick the newest Android version.
- **SDK Tools:** tick **Build-Tools**, **Command-line Tools (latest)**, **Emulator**, **Platform-Tools**.
- Click **Apply → OK**.

### A6. Create the virtual phone
Open **More Actions → Virtual Device Manager → +** → **Pixel 8** → a system image marked
**arm64-v8a** → **Finish**.

### A7. Connect Terminal to the Android tools
Paste the whole block **once**:
```bash
cat >> ~/.zshrc << 'EOF'
export ANDROID_HOME="$HOME/Library/Android/sdk"
export JAVA_HOME="/Applications/Android Studio.app/Contents/jbr/Contents/Home"
export PATH="$ANDROID_HOME/platform-tools:$ANDROID_HOME/emulator:$PATH"
EOF
source ~/.zshrc
adb --version                # ✅ Android Debug Bridge version …
```

### A8. Install VS Code and the C# extension
1. Download VS Code from <https://code.visualstudio.com> and move it to **Applications**.
2. In VS Code, open **Extensions** (**Cmd + Shift + X**) → search **C#** → install the one by
   **Microsoft**.

### A9. Install Ollama (for Ask AI)
1. Download Ollama from <https://ollama.com> and open it. A llama icon appears in the menu bar.
2. Download a model:
   ```bash
   ollama pull llama3.2
   ollama list                # ✅ shows llama3.2
   ```

### A10. Put the project in place
1. Unzip `Living_Expenses_Tracker.zip` into **Downloads**, so the path is
   `~/Downloads/Living_Expenses_Tracker`.
2. Delete any old copies and **empty the Bin**.
3. Avoid OneDrive/iCloud folders and paths with spaces.

### A11. Open the project in VS Code
1. **File → Open Folder → Downloads → Living_Expenses_Tracker → Open** (trust the authors: **Yes**).
2. Open the terminal with **Ctrl + `** and run:
   ```bash
   pwd                        # ✅ /Users/<you>/Downloads/Living_Expenses_Tracker
   chmod +x scripts/run-android.sh
   ```

### A12. Install the Android platform the project needs (first time only)
```bash
dotnet build expenses_tracker/expenses_tracker.csproj -t:InstallAndroidDependencies -f net11.0-android \
  "-p:AndroidSdkDirectory=$ANDROID_HOME" "-p:JavaSdkDirectory=$JAVA_HOME" "-p:AcceptAndroidSDKLicenses=True"
```
✅ Wait for **Build succeeded**.

### A13. Run the app
1. Make sure the Ollama icon is in the menu bar.
2. **First run** (opens on Register):
   ```bash
   ./scripts/run-android.sh --fresh
   ```
3. **Every run after that:**
   ```bash
   ./scripts/run-android.sh
   ```
   Or press **Cmd + Shift + B**.
4. Check the result: the script ends with **✅ Done!**, and the Login page shows **version 2.0**.

### A14. Optional: iPhone simulator (Mac only)
1. Install **Xcode** from the App Store, open it once and download the **iOS** platform. Then run:
   ```bash
   sudo xcode-select -s /Applications/Xcode.app
   xcodebuild -runFirstLaunch
   xcrun simctl list devices available | grep iPhone
   ```
2. Missing iPhone 16 Pro Max? Create it:
   ```bash
   xcrun simctl create "iPhone 16 Pro Max" com.apple.CoreSimulator.SimDeviceType.iPhone-16-Pro-Max
   ```
3. In VS Code: **Cmd + Shift + P → Tasks: Run Task → Run on iPhone simulator (Mac only)**, then
   paste the simulator ID (the text in brackets).

➡️ Continue with [Part C — Try the app](#part-c--try-the-app).

---

## Part B — Windows

### B1. Check your PC

| Check | How | Need |
|---|---|---|
| Windows version | **Settings → System → About** | Windows 10 or 11, 64-bit |
| Processor | same page | Intel/AMD (x64) or Snapdragon (Arm64) |
| Disk space | **Settings → System → Storage** | 30 GB free |
| Memory | same page | 16 GB recommended |
| Virtualization | **Task Manager → Performance → CPU** | "Virtualization: **Enabled**" |

If virtualization is **Disabled**, turn it on in your PC's BIOS/UEFI settings (often called
*Intel VT-x* or *AMD-V / SVM*). The emulator needs it.

**Opening PowerShell:** press **Start**, type **PowerShell**, press **Enter**. For
"as Administrator", right-click **Windows PowerShell → Run as administrator**.

### B2. Turn on the Windows Hypervisor Platform (for a fast emulator)
1. Press **Start**, type **Turn Windows features on or off**, press **Enter**.
2. Tick **Windows Hypervisor Platform** → **OK**.
3. **Restart** the PC.

### B3. Install the .NET 11 SDK
1. Go to <https://dotnet.microsoft.com/download/dotnet/11.0>. In the **SDK** table, under
   **Windows**, click **x64** (or **Arm64** on a Snapdragon PC).
2. Run the installer.
3. Open a **new** PowerShell window and run:
   ```powershell
   dotnet --version            # ✅ starts with 11.
   ```

### B4. Install the .NET MAUI Android workload
Open **PowerShell as Administrator** and run:
```powershell
dotnet workload install maui-android
dotnet workload list           # ✅ shows maui-android
```
iPhone builds need a Mac, so Windows only needs the Android workload. The project builds
the iPhone version only on a Mac.

### B5. Install Android Studio
1. Go to <https://developer.android.com/studio> → **Download Android Studio** for **Windows**.
2. Run the installer (keep the default options), open Android Studio and choose the
   **Standard** setup.

### B6. Install the Android tools
In Android Studio, open **More Actions → SDK Manager**:
- **SDK Platforms:** tick the newest Android version.
- **SDK Tools:** tick **Build-Tools**, **Command-line Tools (latest)**, **Emulator**, **Platform-Tools**.
- Click **Apply → OK**.

### B7. Create the virtual phone
1. Open **More Actions → Virtual Device Manager → +** → **Pixel 8**.
2. Choose a system image that matches your processor:
   - **Intel/AMD PC:** an image marked **x86_64**
   - **Snapdragon PC:** an image marked **arm64-v8a**
3. Click **Finish**.

### B8. Tell Windows where the Android tools are
In a normal PowerShell window, run these **three lines once**:
```powershell
[Environment]::SetEnvironmentVariable("ANDROID_HOME", "$env:LOCALAPPDATA\Android\Sdk", "User")
[Environment]::SetEnvironmentVariable("JAVA_HOME", "C:\Program Files\Android\Android Studio\jbr", "User")
[Environment]::SetEnvironmentVariable("Path", [Environment]::GetEnvironmentVariable("Path","User") + ";$env:LOCALAPPDATA\Android\Sdk\platform-tools;$env:LOCALAPPDATA\Android\Sdk\emulator", "User")
```
**Close every PowerShell and VS Code window**, open a new PowerShell, and check:
```powershell
adb --version                  # ✅ Android Debug Bridge version …
& "$env:JAVA_HOME\bin\java.exe" -version   # ✅ openjdk version …
```
If Android Studio is installed somewhere else, change the `JAVA_HOME` path to match.

### B9. Install VS Code and the C# extension
1. Download VS Code from <https://code.visualstudio.com> and run the installer. Tick
   **Add to PATH** and **Add "Open with Code"**.
2. In VS Code, open **Extensions** (**Ctrl + Shift + X**) → search **C#** → install the one by
   **Microsoft**.

### B10. Install Ollama (for Ask AI)
1. Download **Ollama for Windows** from <https://ollama.com> and run it. A llama icon appears in
   the system tray (bottom right).
2. In PowerShell:
   ```powershell
   ollama pull llama3.2
   ollama list                  # ✅ shows llama3.2
   ```

### B11. Put the project in place
1. Create the folder `C:\Projects`.
2. Right-click `Living_Expenses_Tracker.zip` → **Extract All…** → extract into `C:\Projects`.
   The path should be `C:\Projects\Living_Expenses_Tracker`. Make sure it isn't
   `C:\Projects\Living_Expenses_Tracker\Living_Expenses_Tracker`.
3. **Why `C:\Projects`?** On many PCs, Desktop and Documents are inside **OneDrive**, and user
   names can contain spaces. Both can break Android builds, and Windows also has a path-length
   limit. A short path avoids all three.

### B12. Open the project in VS Code
1. **File → Open Folder → C:\Projects\Living_Expenses_Tracker → Select Folder** (trust the
   authors: **Yes**).
2. Open the terminal with **Ctrl + `**. It opens PowerShell. Run:
   ```powershell
   pwd                          # ✅ C:\Projects\Living_Expenses_Tracker
   Unblock-File .\scripts\run-android.ps1
   ```
   `Unblock-File` tells Windows the script from the zip is safe to run.

### B13. Install the Android platform the project needs (first time only)
```powershell
dotnet build expenses_tracker/expenses_tracker.csproj -t:InstallAndroidDependencies -f net11.0-android "-p:AndroidSdkDirectory=$env:ANDROID_HOME" "-p:JavaSdkDirectory=$env:JAVA_HOME" "-p:AcceptAndroidSDKLicenses=True"
```
✅ Wait for **Build succeeded**.

### B14. Run the app
1. Make sure the Ollama icon is in the system tray.
2. **First run** (opens on Register):
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\run-android.ps1 -Fresh
   ```
3. **Every run after that:**
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\scripts\run-android.ps1
   ```
   Or press **Ctrl + Shift + B**, which picks the Windows script automatically.
4. Check the result: the script ends with **[OK] Done!**, and the Login page shows **version 2.0**.

➡️ Continue with [Part C — Try the app](#part-c--try-the-app).

---

## Part C — Try the app

Same on Mac and Windows:

1. **Register:**
   - Step 1 of 2: full name, username, password (8+ characters with a letter and a number).
   - Step 2 of 2: email, security question and answer → **Create account** → **Go to login**.
2. **Log in** with your username and password. You'll do this every time the app opens.
3. **Start the month:** in the "It's a new month" guide, tap **Start my month**:
   - link a test bank: any name, sort code `12-34-56`, account number `12345678`
   - set a budget, e.g. `1000`, and keep "move to card" ticked
4. **Pay:** tap the purple contactless button → **Corner Supermarket** → `12.40` → **Tap to pay**.
5. **Look around:** Home, Expenses, Wallet, Reports.
6. **Ask AI:** tap the round ✨ button → *How am I doing this month?*
7. **Notification:** go to Wallet → **Start-of-month reminder** → **Turn on** → **Allow** → **Test**,
   then swipe down from the top of the emulator screen.
8. **Log out:** tap the arrow at the top right → **Log out**.
9. **Forgot details:** on Login tap **Forgot username or password?**.

---

## Part D — Everyday commands

Run these from the project folder in the VS Code terminal.

| What | Mac (Terminal) | Windows (PowerShell) |
|---|---|---|
| Run the app | `./scripts/run-android.sh` | `powershell -ExecutionPolicy Bypass -File .\scripts\run-android.ps1` |
| Fresh start (opens on Register) | `./scripts/run-android.sh --fresh` | same as above + ` -Fresh` |
| Run from VS Code | **Cmd + Shift + B** | **Ctrl + Shift + B** |
| Other tasks (Build only, Clean) | **Cmd + Shift + P → Tasks: Run Task** | **Ctrl + Shift + P → Tasks: Run Task** |
| See connected devices | `adb devices` | `adb devices` |
| Stop the emulator | `adb emu kill` | `adb emu kill` |
| Check Ollama models | `ollama list` | `ollama list` |
| Preview the README | **Cmd + Shift + V** | **Ctrl + Shift + V** |

---

## Part E — Troubleshooting

### Both Mac and Windows

| Problem | Fix |
|---|---|
| `dotnet` is not recognised / not found | Install .NET (A2 / B3), then close and reopen the terminal and VS Code |
| `workloads must be installed` | Mac: `cd expenses_tracker` → `sudo dotnet workload restore` · Windows (Admin PowerShell): `cd expenses_tracker` → `dotnet workload restore` |
| `Could not find android.jar for API level …` | Run A12 / B13 again |
| `Android SDK not found` / `adb` not recognised | Redo A7 / B8, then **restart VS Code** |
| `No virtual device found` | Create one (A6 / B7) |
| Script says the folder is in the Bin/Recycle Bin or has spaces | Move the project (A10 / B11) |
| App opens straight to Home, or no "version 2.0" | You're running an old copy: check `pwd`, then do a fresh run |
| Two app icons that look the same | The script removes the old one; or long-press it → **App info → Uninstall** |
| Wrong time or date | Needs internet; or emulator **Settings → System → Date & time → Set time automatically** |
| No notification | Emulator **Settings → Apps → Living Expenses Tracker → Notifications → On**, then Wallet → **Turn on** |
| Ask AI: "Can't reach Ollama" | Start Ollama; in Ask AI ⚙ the server must be `http://10.0.2.2:11434` → **Check connection** |
| Ask AI: "no models" | `ollama pull llama3.2` |
| `BUILD FAILED` | Copy the lines that contain **error** and search for them, or ask for help |

### Mac only

| Problem | Fix |
|---|---|
| `zsh: permission denied: ./scripts/run-android.sh` | `chmod +x scripts/run-android.sh` |
| `warning NU1900 … http-cache is denied` | `sudo chown -R $(whoami) ~/.local ~/.nuget` |

### Windows only

| Problem | Fix |
|---|---|
| "running scripts is disabled on this system" | Use the full `powershell -ExecutionPolicy Bypass -File …` command, or once: `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` |
| The emulator won't start, or is very slow | Turn on virtualization (B1) and the Windows Hypervisor Platform (B2), then restart |
| "x86_64 emulation currently requires hardware acceleration" | Same as above: turn on virtualization / Hypervisor Platform |
| Error mentioning a path that is too long | Keep the project at `C:\Projects\Living_Expenses_Tracker`; optionally turn on long paths (Admin PowerShell): `New-ItemProperty -Path "HKLM:\SYSTEM\CurrentControlSet\Control\FileSystem" -Name LongPathsEnabled -Value 1 -PropertyType DWORD -Force` |
| `JAVA_HOME` points to a folder that doesn't exist | Find Android Studio's `jbr` folder (usually `C:\Program Files\Android\Android Studio\jbr`) and redo B8 with that path |
| Ask AI can't connect, Windows Firewall prompt | Click **Allow access** for Ollama, then **Check connection** again |

---

*See `README.md` for what the app does and how the code is organised.*
