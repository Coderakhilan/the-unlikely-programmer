#!/bin/sh
# Adds The Unlikely Programmer to your applications menu and desktop, with its icon.
# Linux programs can't carry their own icon, so the launcher points at the icon inside the game folder.
# Run it from anywhere:  sh add-to-menu.sh      (move the game folder? run it again)

DIR="$(cd "$(dirname "$0")" && pwd)"
EXE="$DIR/The Unlikely Programmer.x86_64"
ICON="$DIR/The Unlikely Programmer_Data/Resources/UnityPlayer.png"

if [ ! -f "$EXE" ]; then
    echo "Can't find \"$EXE\". Keep this script inside the game folder."
    exit 1
fi
chmod +x "$EXE"

APPS="${XDG_DATA_HOME:-$HOME/.local/share}/applications"
mkdir -p "$APPS"
ENTRY="$APPS/the-unlikely-programmer.desktop"

cat > "$ENTRY" <<EOF
[Desktop Entry]
Type=Application
Name=The Unlikely Programmer
Comment=A janitor learns SQL to save his daughter
Exec="$EXE"
Path=$DIR
Icon=$ICON
Terminal=false
Categories=Game;
StartupWMClass=The Unlikely Programmer.x86_64
EOF
chmod +x "$ENTRY"

# a desktop shortcut too, if there is a desktop folder
DESKTOP="$(xdg-user-dir DESKTOP 2>/dev/null || echo "$HOME/Desktop")"
if [ -d "$DESKTOP" ]; then
    cp "$ENTRY" "$DESKTOP/the-unlikely-programmer.desktop"
    chmod +x "$DESKTOP/the-unlikely-programmer.desktop"
    gio set "$DESKTOP/the-unlikely-programmer.desktop" metadata::trusted true 2>/dev/null
fi

# the icon on the game file itself, in file managers that support it
gio set "$EXE" metadata::custom-icon "file://$ICON" 2>/dev/null

update-desktop-database "$APPS" 2>/dev/null
echo "Done. The Unlikely Programmer is in your applications menu (Games) and on your desktop."
