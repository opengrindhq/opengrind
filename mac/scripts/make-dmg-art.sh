#!/bin/sh
# Renders the DMG's window picture and disk icon (scripts/app/dmg/*.svg) into scripts/app/dmg/background.png,
# background@2x.png and VolumeIcon.icns. Needs Google Chrome for the SVG filters, like make-icon.sh; the outputs are
# committed, so builds don't.
set -e
cd "$(dirname "$0")/app/dmg"
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
[ -x "$CHROME" ] || { echo "make-dmg-art.sh needs Google Chrome at $CHROME" >&2; exit 1; }
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
render() { # svg, out png, width, height, scale
  "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor="$5" --window-size="$3,$4" \
    --allow-file-access-from-files --default-background-color=00000000 --screenshot="$2" "file://$PWD/$1" 2>/dev/null
}
render background.svg background.png 640 380 1
render background.svg background@2x.png 640 380 2
render volume.svg "$WORK/volume.png" 1024 1024 1
SET="$WORK/VolumeIcon.iconset"; mkdir "$SET"
for s in 16 32 128 256 512; do
  sips -z $s $s "$WORK/volume.png" --out "$SET/icon_${s}x${s}.png" >/dev/null
  sips -z $((s * 2)) $((s * 2)) "$WORK/volume.png" --out "$SET/icon_${s}x${s}@2x.png" >/dev/null
done
iconutil -c icns "$SET" -o VolumeIcon.icns
echo "app/dmg/background.png, app/dmg/background@2x.png, app/dmg/VolumeIcon.icns"
