#!/usr/bin/env bash
# Playnite Personal launcher for Linux.
# Playnite is a WPF/.NET Framework (Windows-only) application, so this runs the Windows build through Wine.
#
# Environment overrides:
#   PLAYNITE_PERSONAL_PREFIX   Wine prefix        (default: ~/.local/share/playnite-personal/prefix)
#   PLAYNITE_PERSONAL_DATA     Playnite user data (default: ~/.local/share/playnite-personal/data)
#   PLAYNITE_PERSONAL_HWRENDER=1  don't pass --forcesoftrender (hardware rendering, may glitch under Wine)
set -euo pipefail

HERE="$(cd "$(dirname "$(readlink -f "${BASH_SOURCE[0]}")")" && pwd)"
APP_EXE="$HERE/app/Playnite.DesktopApp.exe"
DATA_HOME="${XDG_DATA_HOME:-$HOME/.local/share}/playnite-personal"
export WINEPREFIX="${PLAYNITE_PERSONAL_PREFIX:-$DATA_HOME/prefix}"
export WINEDEBUG="${WINEDEBUG:--all}"
USER_DATA="${PLAYNITE_PERSONAL_DATA:-$DATA_HOME/data}"
READY_FLAG="$WINEPREFIX/.playnite-personal-ready"

die() {
    echo "playnite-personal: $*" >&2
    if command -v notify-send >/dev/null 2>&1; then notify-send "Playnite Personal" "$*" || true; fi
    exit 1
}

command -v wine >/dev/null 2>&1 || die "Wine is not installed. Install wine (9.0 or newer) with your package manager."
[ -f "$APP_EXE" ] || die "Missing $APP_EXE (the app/ folder must stay next to this script)."

if [ ! -f "$READY_FLAG" ]; then
    command -v winetricks >/dev/null 2>&1 || die "winetricks is not installed. It is needed once to install .NET Framework 4.8 into the Wine prefix."
    echo "First run: preparing Wine prefix $WINEPREFIX"
    echo "Installing corefonts + .NET Framework 4.8. This takes several minutes, installer windows may appear."
    mkdir -p "$WINEPREFIX"
    wineboot --init
    winetricks -q corefonts dotnet48 win10
    wineserver -w
    touch "$READY_FLAG"
fi

# Keep library/settings outside the app folder, so updating = replacing app/ only.
mkdir -p "$USER_DATA"
USER_DATA_WIN="$(winepath -w "$USER_DATA" 2>/dev/null || true)"

args=()
if [ "${PLAYNITE_PERSONAL_HWRENDER:-0}" != "1" ]; then
    args+=(--forcesoftrender)
fi
if [ -n "$USER_DATA_WIN" ]; then
    args+=(--userdatadir "$USER_DATA_WIN")
fi

cd "$HERE/app"
exec wine "$APP_EXE" "${args[@]}" "$@"
