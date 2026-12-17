# Living Expenses Tracker (Pebble)

A mobile app for managing **everyday living expenses**, built with **C# and .NET MAUI**.
The screens are written in **HTML and CSS** (Razor components) and run inside a native
MAUI app on **Android** and **iPhone**.

The user **registers** and **logs in** every time the app opens. At the start of each
month they get a **notification** to fetch money from their bank, **decide a budget** and
start spending with a **virtual Pebble card** using **tap to pay**. Every payment is added
to their monthly expenses, and charts, reports and an **Ask AI** chatbot (a local LLM via
**Ollama**) help them stay on track.

| | |
|---|---|
| **Student** | _your name_ — _student number_ |
| **Module** | Mobile Application Development |
| **Course** | _your course_, University for the Creative Arts |
| **Language / framework** | C# · .NET 11 · .NET MAUI Blazor Hybrid · HTML/CSS |
| **Platforms** | Android (tested on the Android Studio emulator) · iOS |
| **App name / ID / version** | Living Expenses Tracker · `com.yourname.expensestracker` · 2.0 |

> **Note:** banking in this app is **simulated**. It never connects to a real bank and no
> real money moves.

---

## Contents

1. [Features](#1-features)
2. [Requirements](#2-requirements)
3. [How to run the project — step by step](#3-how-to-run-the-project--step-by-step)
4. [How to use the app — step by step](#4-how-to-use-the-app--step-by-step)
5. [How the project works — step by step](#5-how-the-project-works--step-by-step)
6. [Project structure — every folder and file](#6-project-structure--every-folder-and-file)
7. [Data and security](#7-data-and-security)
8. [Troubleshooting](#8-troubleshooting)
9. [Limitations and future work](#9-limitations-and-future-work)
10. [Credits](#10-credits)

---

## 1. Features

| Feature | What the user can do |
|---|---|
| **Register** | Two short steps: (1) full name, username, password · (2) email, security question and answer |
| **Login** | Username + password, required **every time the app opens** and after 30 seconds away from the app |
| **Forgot details** | Email or username → security question → keep/change the username and set a new password |
| **Logout** | Arrow button at the top right → "Log out?" → back to the Login page |
| **Real time and date** | Live UK time, day, date and month, corrected from the internet and updated every second |
| **Start of month** | Notification on the 1st at 09:00 → guide: **fetch money from your bank → decide your budget → start spending** |
| **Home** | Greeting · spent this month · budget (✏️ edit) · card balance · 6-month chart · top categories · recent expenses |
| **Budget** | Set or change this month's budget · % used · amount left · safe to spend per day |
| **Wallet & card** | Virtual debit card · link bank (account name, sort code, account number) · add money · move to bank · freeze · card activity · reminder settings |
| **Tap to pay** | Shop + amount → tap → approved (saved as an expense) or declined (frozen card / not enough money) |
| **Expenses** | This month or all time · search · filter by category · delete (card payments are refunded) |
| **Add expense** | Amount, category, date, merchant · always paid from your Pebble card balance · add/rename categories |
| **Reports** | Spending vs last month · by category · budget ring · tips |
| **Scan receipt** | Simulated scan → review items → choose categories → save |
| **Ask AI** | ✨ button → chat about your spending and the app, answered by Ollama on your computer |

### Screenshots

Running on the Android emulator (banking is simulated; the figures are demo data).

| Login | Home | Wallet |
|:---:|:---:|:---:|
| <img src="docs/screenshots/login.png" width="220" alt="Login page"> | <img src="docs/screenshots/home.png" width="220" alt="Home: spent, budget, card balance and 6-month chart"> | <img src="docs/screenshots/wallet.png" width="220" alt="Wallet: virtual Pebble card and balance"> |
| Login is required every time the app opens | Spent, budget, card balance and trend | Virtual card, add money, to bank, freeze, pay |

| Expenses | Reports | Ask AI |
|:---:|:---:|:---:|
| <img src="docs/screenshots/expenses.png" width="220" alt="Expenses list with search and filters"> | <img src="docs/screenshots/reports.png" width="220" alt="Reports: insight and spending by category"> | <img src="docs/screenshots/ask-ai.png" width="220" alt="Ask AI chat panel"> |
| Search, filter and delete expenses | Insight, categories and budget ring | Local Ollama chatbot |

---

## 2. Requirements

| Tool | Why | Where |
|---|---|---|
| Mac with Apple Silicon (M1–M5) | development computer | — |
| **.NET 11 SDK** (macOS Arm64) | builds the C# code | <https://dotnet.microsoft.com/download/dotnet/11.0> |
| **.NET MAUI workloads** | Android + iOS support | installed with one command (Step 2) |
| **Android Studio** | Android SDK + emulator | <https://developer.android.com/studio> |
| **VS Code** + **C#** extension | code editor | <https://code.visualstudio.com> |
| **Ollama** + a model | Ask AI chatbot | <https://ollama.com> |
| Xcode (optional) | only for the iPhone simulator | Mac App Store |

---

## 3. How to run the project — step by step

### Part A — Install the tools (one time only)

**Step 1 — Install .NET 11.**
Download the **macOS Arm64** installer and run it. Then open **Terminal** and check:
```bash
dotnet --version        # should start with 11.
```

**Step 2 — Install the .NET MAUI workloads.**
```bash
sudo dotnet workload install maui-android maui-ios
```
Type your Mac password when asked (nothing appears while you type). Check with:
```bash
dotnet workload list    # should list maui-android and maui-ios
```

**Step 3 — Install Android Studio.**
Download the **Mac with Apple chip** version, open it and choose the **Standard** setup.

**Step 4 — Install the Android tools.**
In Android Studio, open **More Actions → SDK Manager**:
- **SDK Platforms:** tick the newest Android version.
- **SDK Tools:** tick **Build-Tools**, **Command-line Tools**, **Emulator**, **Platform-Tools**.
- Click **Apply**.

**Step 5 — Create a virtual phone.**
Open **More Actions → Virtual Device Manager → +** → **Pixel 8** → an **arm64-v8a** system
image → **Finish**.

**Step 6 — Connect Terminal to the Android tools.** Paste this block into Terminal:
```bash
cat >> ~/.zshrc << 'EOF'
export ANDROID_HOME="$HOME/Library/Android/sdk"
export JAVA_HOME="/Applications/Android Studio.app/Contents/jbr/Contents/Home"
export PATH="$ANDROID_HOME/platform-tools:$ANDROID_HOME/emulator:$PATH"
EOF
source ~/.zshrc
adb --version           # should print "Android Debug Bridge version …"
```

**Step 7 — Install VS Code** and the **C#** extension (Extensions panel → search "C#" →
Install).

**Step 8 — Install Ollama** (for Ask AI), open it, then download a model:
```bash
ollama pull llama3.2
ollama list             # should show llama3.2
```

### Part B — Set up the project (one time only)

**Step 9 — Put the project in Downloads.**
Unzip `Living_Expenses_Tracker.zip` into **Downloads**, so you have
`~/Downloads/Living_Expenses_Tracker`.
- Delete old copies, and **empty the Bin**, so you can't open the wrong one.
- Don't use OneDrive/iCloud or folder names with spaces.

**Step 10 — Open it in VS Code.**
**File → Open Folder → Downloads → Living_Expenses_Tracker → Open.**

**Step 11 — Open the VS Code terminal** (**Ctrl + `**) and check you're in the right place:
```bash
pwd                     # /Users/<you>/Downloads/Living_Expenses_Tracker
```

**Step 12 — Allow the run script to run:**
```bash
chmod +x scripts/run-android.sh
```

**Step 13 — Install the Android platform this project needs** (first time only):
```bash
dotnet build expenses_tracker/expenses_tracker.csproj -t:InstallAndroidDependencies -f net11.0-android \
  "-p:AndroidSdkDirectory=$ANDROID_HOME" "-p:JavaSdkDirectory=$JAVA_HOME" "-p:AcceptAndroidSDKLicenses=True"
```
Wait for **Build succeeded**.

### Part C — Run the app

**Step 14 — Check Ollama is running** (its icon is in the Mac menu bar).

**Step 15 — First run (fresh start):**
```bash
./scripts/run-android.sh --fresh
```
`--fresh` clears any old app data, so the app opens on **Create your account**.

**Step 16 — Every run after that:**
```bash
./scripts/run-android.sh
```
Or press **Cmd + Shift + B** in VS Code. The script:
1. checks the folder (not in the Bin, no spaces)
2. starts the emulator if it isn't running
3. removes the old duplicate app, if there is one
4. builds, installs and opens the app
5. prints **✅ Done!** or **❌ BUILD FAILED**

**Step 17 — Check it's the right version:** the Login page shows **version 2.0** at the bottom.

**Step 18 — After changing code:** save (**Cmd + S**) and run Step 16 again.

**Optional — iPhone simulator:** install **Xcode**, open it once, then in VS Code choose
**Cmd + Shift + P → Tasks: Run Task → Run on iPhone simulator**.

---

## 4. How to use the app — step by step

**Step 1 — Register (first launch).**
1. *Step 1 of 2:* enter your full name, a username and a password (8+ characters with a
   letter and a number). The checklist turns green as you go. Tap **Continue**.
2. *Step 2 of 2:* enter your email, choose a security question and type the answer. Tap
   **Create account**, then **Go to login**.

**Step 2 — Log in** with your username and password. You'll do this every time you open the
app, and after 30 seconds away from it.

**Step 3 — Start the month.** The **"It's a new month"** guide appears. Tap
**Start my month**:
1. **Fetch money from your bank:** enter the account name, sort code (e.g. `12-34-56`) and
   account number (e.g. `12345678`).
2. **Decide your budget:** e.g. £1,000, with "move to card" ticked.
3. **Start spending:** the money is now on your Pebble card.

Keep **"Remind me on the 1st of every month"** ticked and tap **Allow** for notifications.

**Step 4 — Pay.** Tap the purple contactless button in the middle of the bottom bar →
choose *Corner Supermarket* → enter `12.40` → **Tap to pay** → **Done**.

**Step 5 — Check your money.**
- **Home:** spent, budget left, card balance, chart.
- **Expenses:** the new payment.
- **Wallet:** card activity.
- **Reports:** spending by category.

**Step 6 — Add an expense by hand.** On Home tap **Add manually**, or on Expenses tap
**Add expense**.

**Step 7 — Ask AI.** Tap the round ✨ button → *"How am I doing this month?"*.

**Step 8 — Test the notification.** Go to **Wallet → Start-of-month reminder → Test**, then
swipe down from the top of the screen.

**Step 9 — Log out.** Tap the arrow at the top right → **Log out**.

**Step 10 — Forgot details.** On Login tap **Forgot username or password?**:
1. Enter your email or username.
2. Answer your security question.
3. Set a new password, then log in.

---

## 5. How the project works — step by step

### 5.1 When the app starts
1. **Android** runs `Platforms/Android/MainApplication.cs`; **iPhone** runs
   `Platforms/iOS/AppDelegate.cs`. Both call `MauiProgram.CreateMauiApp()`.
2. **`MauiProgram.cs`** registers the HTML view (`BlazorWebView`) and creates **one shared
   copy** of each service: `AuthService`, `ExpenseStore`, `UiState`, `AiAssistantService`
   and `MonthlyReminder`.
3. The services **load saved data** from the app's private folder
   (`pebble-account.json`, `expenses_tracker-data.json`).
4. **`App.xaml.cs`** opens the window with **`MainPage.xaml`**, which holds the
   `BlazorWebView`. That loads `wwwroot/index.html` and `wwwroot/css/app.css`.
   `SafeAreaEdges="Container"` keeps the app clear of the status bar and camera.
5. **`Components/Routes.razor`** is the **login gate**:
   - not logged in → `Auth/AuthScreens.razor` (Register if no account yet, otherwise Login)
   - logged in → the page router, which shows pages inside `Layout/MainLayout.razor`
6. `Routes.razor` also calls **`AppClock.SyncAsync()`** to get the real time from the internet.

### 5.2 Register, login, forgot, logout
1. **Register** (`RegisterForm.razor`): step 1 checks the name, username and password. Step 2
   calls `AuthService.Register()`, which hashes the password and security answer
   (PBKDF2-SHA256 + salt) and saves the account.
2. **Login** (`LoginForm.razor` → `AuthService.Login()`): hashes the typed password and
   compares it with the saved hash. After 5 wrong tries, login locks for 30 seconds.
3. **Every time:** `IsLoggedIn` always starts as `false`, so the Login page shows each time
   the app opens. `App.xaml.cs` also logs out after more than 30 seconds in the background.
4. **Forgot** (`ForgotForm.razor`): `StartRecovery()` → `VerifyRecoveryAnswer()` →
   `ResetCredentials()`.
5. **Logout:** the arrow calls `UiState.AskLogout()`, which shows `LogoutConfirm.razor`.
   **Log out** closes the pop-ups, goes to Home and calls `AuthService.Logout()`.

### 5.3 Screens and navigation
`MainLayout.razor` draws the frame:
- `Header.razor` — logo, live clock, logout
- `Sidebar.razor` — the menu on wide screens
- `MobileNav.razor` — the bottom tabs on phones
- `AskAiPanel.razor` — the Ask AI button and panel
- `MonthStartPrompt.razor` — the start-of-month guide
- any open pop-up

| Route | Page | Purpose |
|---|---|---|
| `/` | `Pages/Overview.razor` | Home dashboard |
| `/expenses` | `Pages/Expenses.razor` | list, search, filters |
| `/pay` | `Pages/Pay.razor` | tap to pay |
| `/wallet` | `Pages/Wallet.razor` | card, balance, bank, reminder |
| `/reports` | `Pages/Reports.razor` | monthly report |
| `/scan` | `Pages/Scan.razor` | scan a receipt |

### 5.4 How screens stay up to date
1. Screens don't store money data. They read it from `ExpenseStore` (e.g. `Store.Balance`).
2. A user action calls an `ExpenseStore` method (e.g. `PayByCard`, `SetBudget`).
3. `ExpenseStore` updates its data, **saves the JSON file** and raises `Changed`.
4. Every screen inherits `StoreComponent.cs`, which hears `Changed` and **re-draws**.

### 5.5 Start of month
1. `MonthlyReminder.TurnOnAsync()` asks for notification permission.
2. **Android** (`MonthlyReminder.Android.cs`): sets an alarm for the next **1st at 09:00**.
   `MonthlyReminderReceiver` shows the notification and books the next month.
3. **iPhone** (`MonthlyReminder.iOS.cs`): one repeating calendar notification (day 1, 09:00).
4. **Opening the app** in a month with no budget shows `MonthStartPrompt.razor` (once per
   month). **Start my month** opens `WalletSheet.razor`: link the bank → set the budget →
   move the money to the card.

### 5.6 Budget, bank and card (simulated)
- **Budget:** `Store.SetBudget()`, saved per month (e.g. `"2026-11"`).
- **Bank:** `Store.LinkBankAsync()` checks the sort code (6 digits) and account number
  (8 digits). The full number goes to **SecureStorage**; only the last 4 digits are kept.
- **Card balance:** money in (top-ups, refunds) − money out (payments, withdrawals), from the
  `WalletEntry` list.

### 5.7 Tap to pay
1. `Pay.razor`: enter a shop and amount. A category is suggested from the shop name.
2. **Tap to pay** shows the contactless animation (about 1.6 seconds).
3. `Store.PayByCard()` declines the payment if the card is frozen or the balance is too low.
4. If approved, it saves an **Expense** and a **Payment** entry, and the phone vibrates. The
   result screen shows the new balance and how much budget is left.

### 5.8 Real time, date and month
1. `AppClock.cs` reads the correct time from the internet (the web server's `Date` header)
   and converts it to **UK time** (Europe/London).
2. All screens use `AppClock.Now` / `AppClock.Today`, so the date is right even when the
   emulator's clock is wrong.
3. `LiveClock.razor` ticks every second. At midnight it refreshes every screen, so "today"
   and "this month" move on by themselves.

### 5.9 Figures and charts
- spent = total of this month's expenses
- % used = spent ÷ budget × 100
- left = budget − spent
- safe per day = left ÷ days left
- the 6-month chart is an SVG line drawn in `Overview.razor`

### 5.10 Ask AI (Ollama)
1. `AskAiPanel.razor` sends the question to `AiAssistantService.SendAsync()`.
2. The service adds a **system prompt** (how the app works + a summary of this month's
   data; never bank numbers or passwords) and the recent chat.
3. It calls Ollama at `POST /api/chat` (emulator `http://10.0.2.2:11434`; iPhone simulator
   `http://localhost:11434`) with streaming on.
4. The answer arrives piece by piece and appears word by word. **Stop** cancels it.
5. **⚙ Settings** changes the server and model (the model list comes from `GET /api/tags`).

---

## 6. Project structure — every folder and file

```
Living_Expenses_Tracker/                     ← open this folder in VS Code
│
├── README.md                                this guide
├── .gitignore                               files Git should not upload (build output, secrets)
├── expenses_tracker.sln                     solution file (opens the project in an IDE)
│
├── .vscode/
│   ├── tasks.json                           VS Code tasks: Run on Android (Cmd+Shift+B),
│   │                                        Fresh start, Build, Run on iPhone, Clean
│   └── extensions.json                      recommends the C# extension
│
├── scripts/
│   └── run-android.sh                       checks folder → starts emulator → builds →
│                                            installs → opens the app (--fresh clears data)
│
└── expenses_tracker/                        THE APP
    │
    ├── expenses_tracker.csproj              platforms (Android, iOS), app name, ID, version,
    │                                        icon, splash screen, NuGet packages
    ├── MauiProgram.cs                       start-up: registers the web view and services
    ├── App.xaml                             shared app colours
    ├── App.xaml.cs                          creates the window; logs out after 30 s in background
    ├── MainPage.xaml                        the only native page: holds the BlazorWebView
    ├── MainPage.xaml.cs                     code-behind for MainPage (no logic)
    │
    ├── Models/                              plain data classes
    │   ├── Expense.cs                       one expense: merchant, category, date, amount, paid with
    │   ├── CategorySummary.cs               total spent in one category this month
    │   ├── ReceiptItem.cs                   one line on a scanned receipt
    │   ├── LinkedBank.cs                    linked bank: account name, sort code, last 4 digits
    │   ├── VirtualCard.cs                   the Pebble card + the result of a tap-to-pay
    │   ├── WalletEntry.cs                   money in/out of the card (top-up, payment, refund…)
    │   ├── UserAccount.cs                   registered user (hashed password and answer)
    │   └── ChatMessage.cs                   one Ask AI message
    │
    ├── Services/                            app logic and saved data
    │   ├── AuthService.cs                   register, login, logout, forgot, lock after 30 s away
    │   ├── ExpenseStore.cs                  expenses, budgets, bank, card, wallet, all figures
    │   ├── MonthlyReminder.cs               start-of-month notification (shared part)
    │   ├── AppClock.cs                      real UK time, corrected from the internet
    │   ├── AiAssistantService.cs            Ask AI: talks to Ollama (local LLM)
    │   ├── UiState.cs                       which pop-up is open, search text
    │   └── Formatter.cs                     £ amounts, dates, sort-code format
    │
    ├── Components/                          the user interface (HTML + C#)
    │   ├── _Imports.razor                   shared @using lines for all components
    │   ├── Routes.razor                     login gate → page router; starts the clock sync
    │   ├── StoreComponent.cs                base class: re-draw when data changes
    │   │
    │   ├── Auth/                            account screens (shown before the app)
    │   │   ├── AuthScreens.razor            switches between Register, Login and Forgot
    │   │   ├── RegisterForm.razor           2-step registration
    │   │   ├── LoginForm.razor              username + password (shows the version)
    │   │   ├── ForgotForm.razor             3-step recovery of username/password
    │   │   ├── PasswordInput.razor          password box with Show/Hide
    │   │   └── PasswordRules.razor          live password checklist
    │   │
    │   ├── Layout/                          the frame around every screen
    │   │   ├── MainLayout.razor             header + page + tabs + pop-ups
    │   │   ├── Header.razor                 logo, live clock, search, logout, Add expense
    │   │   ├── Sidebar.razor                menu on wide screens, user, logout
    │   │   └── MobileNav.razor              bottom tabs: Home, Expenses, Pay, Wallet, Reports
    │   │
    │   ├── Pages/                           one file per screen
    │   │   ├── Overview.razor               Home dashboard  ( / )
    │   │   ├── Expenses.razor               expenses list   ( /expenses )
    │   │   ├── Pay.razor                    tap to pay      ( /pay )
    │   │   ├── Wallet.razor                 card + bank     ( /wallet )
    │   │   ├── Reports.razor                monthly report  ( /reports )
    │   │   └── Scan.razor                   scan receipt    ( /scan )
    │   │
    │   └── Shared/                          reusable parts
    │       ├── AddExpenseModal.razor        "Add an expense" pop-up + category manager
    │       ├── WalletSheet.razor            pop-up: link bank, budget, add money, move to bank
    │       ├── MonthStartPrompt.razor       "It's a new month" 3-step guide
    │       ├── LogoutConfirm.razor          "Log out?" pop-up
    │       ├── AskAiPanel.razor             Ask AI button and chat panel
    │       ├── TransactionList.razor        list of expenses with delete menu
    │       ├── VirtualCardView.razor        picture of the Pebble card
    │       ├── LiveClock.razor              live time / date / month
    │       ├── MiniTrend.razor              small ▲/▼ % badge
    │       ├── DemoNote.razor               "banking is simulated" note
    │       ├── Brand.razor                  Pebble logo
    │       └── Icon.razor                   all line icons
    │
    ├── wwwroot/                             web files shown inside the app
    │   ├── index.html                       HTML host page
    │   └── css/app.css                      all styles (numbered sections; contents at the top)
    │
    ├── Platforms/
    │   ├── Android/
    │   │   ├── AndroidManifest.xml          permissions: internet, notifications, local http
    │   │   ├── MainActivity.cs              Android main screen
    │   │   ├── MainApplication.cs           starts MAUI on Android
    │   │   ├── MonthlyReminder.Android.cs   monthly alarm + notification
    │   │   └── Resources/values/colors.xml  Android theme colours
    │   └── iOS/
    │       ├── AppDelegate.cs               starts MAUI on iPhone
    │       ├── Program.cs                   iOS entry point
    │       ├── Info.plist                   iOS settings (local network for Ask AI)
    │       └── MonthlyReminder.iOS.cs       monthly calendar notification
    │
    └── Resources/
        ├── AppIcon/appicon.svg              icon background (purple)
        ├── AppIcon/appiconfg.svg            icon foreground (wallet)
        └── Splash/splash.svg                splash screen
```

Every code file starts with a comment explaining what it does, and longer files are split
into commented sections.

---

## 7. Data and security
- **Passwords and security answers** are saved only as **salted PBKDF2-SHA256 hashes**
  (100,000 iterations), never as plain text.
- **Login every time** the app opens, and again after 30 seconds in the background.
- **5 wrong attempts** lock login (and the security question) for 30 seconds.
- **Bank account number** is stored in **SecureStorage**; only the last 4 digits are shown.
- **Ask AI** runs on your own computer through Ollama: no data goes to the internet, and the
  chat is cleared at logout.
- **Storage:** all data stays on the phone, one account per phone.

---

## 8. Troubleshooting

| Problem | Fix |
|---|---|
| No Register / Login page | You're running an old copy. The Login page must show **version 2.0**. Check `pwd` (not in `.Trash`), then run `./scripts/run-android.sh --fresh` |
| Two app icons that look the same | The script removes the old one automatically. You can also long-press the extra icon → **App info → Uninstall** |
| `❌ BUILD FAILED` | Copy the lines with **error** and look them up (or ask for help) |
| `workloads must be installed` | `cd expenses_tracker` then `sudo dotnet workload restore` |
| `Could not find android.jar …` | Run **Step 13** again |
| `Android SDK not found` | `source ~/.zshrc`, then run again |
| Wrong time or date | The app corrects the time from the internet. Without internet, set the emulator: **Settings → System → Date & time → Set time automatically** |
| No start-of-month notification | Allow notifications (**Settings → Apps → Living Expenses Tracker → Notifications**), then Wallet → **Turn on** → **Test** |
| Ask AI can't reach Ollama | Open the Ollama app; in Ask AI ⚙ check `http://10.0.2.2:11434` → **Check connection** |
| Odd build errors | **Cmd + Shift + P → Tasks: Run Task → Clean (delete bin and obj)**, then run again |

---

## 9. Limitations and future work
- "Fetching money from the bank" and card payments are **simulated**. A real version would need
  a licensed Open Banking provider and a card issuer.
- Receipt scanning is simulated (it could use the camera plus text recognition).
- One account per phone, with no cloud backup or email password reset.
- Ask AI needs Ollama running on the computer.
- Ideas: past months view, limits per category, dark mode.

---

## 10. Credits
- UI design: my own Figma Make prototype, *Personal Expenses Tracker App*, rebuilt in .NET MAUI.
- AI: [Ollama](https://ollama.com) with a local model (e.g. Llama 3.2).
- Font: Manrope (Google Fonts). Icons: custom line icons in `Components/Shared/Icon.razor`.
