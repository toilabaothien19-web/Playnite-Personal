#!/usr/bin/env bash
# Removes the menu entry and icons. With --purge also deletes the Wine prefix and ALL Playnite data (library!).
set -euo pipefail

DATA_HOME="${XDG_DATA_HOME:-$HOME/.local/share}"
rm -f "$DATA_HOME/applications/playnite-personal.desktop"
find "$DATA_HOME/icons/hicolor" -name "playnite-personal.png" -delete 2>/dev/null || true
command -v update-desktop-database >/dev/null 2>&1 && update-desktop-database "$DATA_HOME/applications" >/dev/null 2>&1 || true
echo "Menu entry and icons removed."

if [ "${1:-}" = "--purge" ]; then
    target="$DATA_HOME/playnite-personal"
    read -r -p "Delete $target (Wine prefix + library + settings)? [y/N] " answer
    if [ "$answer" = "y" ] || [ "$answer" = "Y" ]; then
        rm -rf "$target"
        echo "Deleted $target"
    fi
fi
