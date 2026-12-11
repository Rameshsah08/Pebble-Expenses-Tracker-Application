#!/usr/bin/env bash
# ============================================================================
# run-android.sh
# Builds the Living Expenses Tracker app and runs it on the Android emulator
# created in Android Studio (or a phone plugged in with USB debugging).
#
#   ./scripts/run-android.sh          normal run (keeps your app data)
#   ./scripts/run-android.sh --fresh  wipe the app first → starts at Register
#
# Steps: check folder → start emulator → remove old duplicate app →
#        build → install → open → say clearly if it worked.
# ============================================================================

APP_ID="com.yourname.expensestracker"   # this app
OLD_APP_ID="com.pebble.expenses"        # an older test version (duplicate icon)

cd "$(dirname "$0")/.." || exit 1
PROJECT_DIR="$(pwd)"

# ----- 1. Check the project folder -----
case "$PROJECT_DIR" in
  *"/.Trash/"*)
    echo "❌ This copy of the project is in the Bin (Trash): $PROJECT_DIR"
    echo "   Unzip the project into Downloads and open that folder instead."
    exit 1 ;;
  *" "*)
    echo "❌ The folder path contains spaces: $PROJECT_DIR"
    echo "   Android builds can fail with spaces. Rename/move it, e.g. ~/Downloads/Living_Expenses_Tracker"
    exit 1 ;;
esac
echo "📁 Project: $PROJECT_DIR"

# ----- 2. Android tools -----
export ANDROID_HOME="${ANDROID_HOME:-$HOME/Library/Android/sdk}"
if [ -z "$JAVA_HOME" ]; then
  if [ -d "/Applications/Android Studio.app/Contents/jbr/Contents/Home" ]; then
    export JAVA_HOME="/Applications/Android Studio.app/Contents/jbr/Contents/Home"
  else
    export JAVA_HOME="$(/usr/libexec/java_home -v 17 2>/dev/null || true)"
  fi
fi
ADB="$ANDROID_HOME/platform-tools/adb"
EMULATOR="$ANDROID_HOME/emulator/emulator"

if [ ! -x "$ADB" ]; then
  echo "❌ Android SDK not found at $ANDROID_HOME"
  echo "   Open Android Studio → More Actions → SDK Manager and install the SDK first."
  exit 1
fi

# ----- 3. Start the emulator if nothing is connected -----
if ! "$ADB" devices | grep -qE "device$"; then
  AVD="$("$EMULATOR" -list-avds | head -1)"
  if [ -z "$AVD" ]; then
    echo "❌ No virtual device found. Create one in Android Studio → Virtual Device Manager."
    exit 1
  fi
  echo "▶ Starting emulator: $AVD"
  nohup "$EMULATOR" -avd "$AVD" >/dev/null 2>&1 &
  "$ADB" wait-for-device
  echo "⏳ Waiting for Android to finish booting..."
  until [ "$("$ADB" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r')" = "1" ]; do sleep 2; done
fi

# ----- 4. Remove the old duplicate app (and, with --fresh, this app's data) -----
"$ADB" uninstall "$OLD_APP_ID" >/dev/null 2>&1 && echo "🧹 Removed old duplicate app ($OLD_APP_ID)"
if [ "$1" = "--fresh" ]; then
  "$ADB" uninstall "$APP_ID" >/dev/null 2>&1
  echo "🧹 Fresh start: app data cleared — the app will open on Register."
fi

# ----- 5. Build, install and open -----
echo "🔨 Building and installing Living Expenses Tracker (version 2.0)..."
if dotnet build expenses_tracker/expenses_tracker.csproj -t:Run -f net11.0-android \
     -p:AndroidSdkDirectory="$ANDROID_HOME" \
     -p:JavaSdkDirectory="$JAVA_HOME"; then
  echo ""
  echo "✅ Done! Version 2.0 is installed and open on the emulator."
  echo "   You should see the Login page (or Register on a fresh install),"
  echo "   with 'version 2.0' at the bottom."
else
  echo ""
  echo "❌ BUILD FAILED — the new version was NOT installed."
  echo "   Any app on the emulator is still the OLD version."
  echo "   Copy the lines above that contain 'error' and ask for help."
  exit 1
fi
