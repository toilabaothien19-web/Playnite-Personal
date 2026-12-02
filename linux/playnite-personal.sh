#!/usr/bin/env bash
# Playnite Personal launcher for Linux.
# Playnite is a WPF/.NET Framework (Windows-only) application, so this runs the Windows build through
# Proton (via umu-launcher, no Steam needed) or plain Wine.
#
# Environment overrides:
#   PLAYNITE_PERSONAL_RUNNER   auto (default: Proton if umu-run is installed, else Wine) | proton | wine
#   PROTONPATH                 Proton to use with umu (default: UMU-Proton, auto-downloaded;
#                              "GE-Proton" = latest GE-Proton, or a full path to a Proton folder)
#   PLAYNITE_PERSONAL_PREFIX   Wine/Proton prefix (default: ~/.local/share/playnite-personal/prefix[-proton])
#   PLAYNITE_PERSONAL_DATA     Playnite user data (default: ~/.local/share/playnite-personal/data)
#   PLAYNITE_PERSONAL_HWRENDER=1  don't pass --forcesoftrender (hardware rendering, may glitch)
set -euo pipefail

HERE="$(cd "$(dirname "$(readlink -f "${BASH_SOURCE[0]}")")" && pwd)"
APP_EXE="$HERE/app/Playnite.DesktopApp.exe"
DATA_HOME="${XDG_DATA_HOME:-$HOME/.local/share}/playnite-personal"
USER_DATA="${PLAYNITE_PERSONAL_DATA:-$DATA_HOME/data}"
RUNNER="${PLAYNITE_PERSONAL_RUNNER:-auto}"

die() {
    echo "playnite-personal: $*" >&2
    if command -v notify-send >/dev/null 2>&1; then notify-send "Playnite Personal" "$*" || true; fi
    exit 1
}

has() { command -v "$1" >/dev/null 2>&1; }

[ -f "$APP_EXE" ] || die "Missing $APP_EXE (the app/ folder must stay next to this script)."

case "$RUNNER" in
    auto)
        if has umu-run; then RUNNER=proton
        elif has wine; then RUNNER=wine
        else die "Neither umu-launcher (Proton) nor Wine is installed. Install one of them (see README.md)."
        fi ;;
    proton) has umu-run || die "PLAYNITE_PERSONAL_RUNNER=proton needs umu-launcher (umu-run)." ;;
    wine)   has wine || die "PLAYNITE_PERSONAL_RUNNER=wine needs Wine 9.0 or newer." ;;
    *)      die "PLAYNITE_PERSONAL_RUNNER must be auto, proton or wine (got '$RUNNER')." ;;
esac

if [ "$RUNNER" = "proton" ]; then
    export WINEPREFIX="${PLAYNITE_PERSONAL_PREFIX:-$DATA_HOME/prefix-proton}"
    export GAMEID="${GAMEID:-0}"            # no game-specific protonfixes
    launcher=(umu-run)
    tricks() { umu-run winetricks "$@"; }
    prefix_init() { umu-run ""; }
else
    export WINEPREFIX="${PLAYNITE_PERSONAL_PREFIX:-$DATA_HOME/prefix}"
    export WINEDEBUG="${WINEDEBUG:--all}"
    launcher=(wine)
    tricks() { has winetricks || die "winetricks is not installed. It is needed once to install .NET Framework 4.8."; winetricks "$@"; }
    prefix_init() { wineboot --init; }
fi

READY_FLAG="$WINEPREFIX/.playnite-personal-ready"
if [ ! -f "$READY_FLAG" ]; then
    echo "First run ($RUNNER): preparing prefix $WINEPREFIX"
    echo "Installing corefonts + .NET Framework 4.8. This takes several minutes, installer windows may appear."
    [ "$RUNNER" = "proton" ] && echo "umu-launcher may first download Proton and the Steam Runtime (a few hundred MB)."
    mkdir -p "$WINEPREFIX"
    prefix_init
    tricks -q corefonts dotnet48 win10
    if [ "$RUNNER" = "wine" ] && has wineserver; then wineserver -w; fi
    touch "$READY_FLAG"
fi

# Keep library/settings outside the app folder, so updating = replacing app/ only.
# Linux paths are visible to Wine/Proton through drive Z:.
mkdir -p "$USER_DATA"
USER_DATA_WIN="Z:$(printf '%s' "$USER_DATA" | tr '/' '\\')"

args=(--userdatadir "$USER_DATA_WIN")
if [ "${PLAYNITE_PERSONAL_HWRENDER:-0}" != "1" ]; then
    args+=(--forcesoftrender)
fi

cd "$HERE/app"
exec "${launcher[@]}" "$APP_EXE" "${args[@]}" "$@"
