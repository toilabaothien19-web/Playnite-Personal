#!/usr/bin/env bash
# Adds Playnite Personal to the application menu of the current user (no root needed).
# Keep this folder where it is: the menu entry points to the launcher inside it.
set -euo pipefail

HERE="$(cd "$(dirname "$(readlink -f "${BASH_SOURCE[0]}")")" && pwd)"
DATA_HOME="${XDG_DATA_HOME:-$HOME/.local/share}"
APPS_DIR="$DATA_HOME/applications"
ICONS_DIR="$DATA_HOME/icons/hicolor"
DESKTOP_FILE="$APPS_DIR/playnite-personal.desktop"
LAUNCHER="$HERE/playnite-personal.sh"

chmod +x "$LAUNCHER" "$HERE/install.sh" "$HERE/uninstall.sh"

mkdir -p "$APPS_DIR" "$ICONS_DIR"
cp -r "$HERE/icons/hicolor/." "$ICONS_DIR/"

# Escape for a quoted Exec= value (Desktop Entry spec): \ " ` $
exec_path=$(printf '%s' "$LAUNCHER" | sed -e 's/\\/\\\\\\\\/g' -e 's/"/\\\\"/g' -e 's/`/\\\\`/g' -e 's/\$/\\\\$/g')

cat > "$DESKTOP_FILE" <<DESKTOP
[Desktop Entry]
Type=Application
Version=1.0
Name=Playnite Personal
GenericName=Game Library Manager
Comment=Personal Desktop-only Playnite build (runs through Wine)
Exec="$exec_path"
Icon=playnite-personal
Terminal=false
Categories=Game;
StartupWMClass=playnite.desktopapp.exe
DESKTOP
chmod 644 "$DESKTOP_FILE"

command -v update-desktop-database >/dev/null 2>&1 && update-desktop-database "$APPS_DIR" >/dev/null 2>&1 || true
command -v gtk-update-icon-cache >/dev/null 2>&1 && gtk-update-icon-cache -q -t "$ICONS_DIR" >/dev/null 2>&1 || true

echo "Installed menu entry: $DESKTOP_FILE"
echo "Start 'Playnite Personal' from the application menu, or run: $LAUNCHER"
