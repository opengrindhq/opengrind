#!/bin/sh
# Renders the app icon (scripts/app/icon/*.svg) into scripts/app/AppIcon.icns and the README's
# icon, from the default drawing as it is. Then renders the drawing once for every other colour
# theme in Sources/OpenGrindApp/Resources/Themes/themes.json, with that theme's "icon" colours put
# in place of the drawing's, into Resources/Themes/Icons/<id>.png (512 px): the app shows that in
# the Dock while it runs, and its Dock plug-in shows it while the app is closed.
# PNGs for themes no longer in the list are removed.
# Needs Google Chrome for the SVG filters; the outputs are committed, so builds don't.
set -e
cd "$(dirname "$0")"
CHROME="/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
THEMES=../Sources/OpenGrindApp/Resources/Themes
[ -x "$CHROME" ] || { echo "make-icon.sh needs Google Chrome at $CHROME" >&2; exit 1; }
WORK=$(mktemp -d)
trap 'rm -rf "$WORK"' EXIT
render() { # svg path, out png
  "$CHROME" --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --window-size=1024,1024 \
    --default-background-color=00000000 --screenshot="$2" "file://$1" 2>/dev/null
}
render "$PWD/app/icon/icon.svg" "$WORK/big.png"
render "$PWD/app/icon/icon-small.svg" "$WORK/small.png"
SET="$WORK/AppIcon.iconset"; mkdir "$SET"
for s in 16 32 128 256 512; do
  src="$WORK/big.png"; [ $s -le 32 ] && src="$WORK/small.png"
  sips -z $s $s "$src" --out "$SET/icon_${s}x${s}.png" >/dev/null
  d=$((s * 2)); src2="$WORK/big.png"; [ $d -le 32 ] && src2="$WORK/small.png"
  sips -z $d $d "$src2" --out "$SET/icon_${s}x${s}@2x.png" >/dev/null
done
iconutil -c icns "$SET" -o app/AppIcon.icns
sips -z 256 256 "$WORK/big.png" --out app/icon/icon-256.png >/dev/null
echo "app/AppIcon.icns, app/icon/icon-256.png"

# One recoloured drawing per non-default theme, and the list of their ids.
mkdir -p "$THEMES/Icons" "$WORK/themes"
python3 - "$THEMES/themes.json" app/icon/icon.svg "$WORK/themes" <<'PY'
import json, re, sys
themes_path, svg_path, out = sys.argv[1:]
data = json.load(open(themes_path))
svg = open(svg_path).read()
by_id = {t["id"]: t for t in data["themes"]}
base = by_id[data["default"]]["icon"]

def colours(icon):
    # The drawing's colours in a fixed order; the three shadow tints all take "shade".
    return (icon["background"] + [icon["bloom"]] + icon["glass"] + [icon["spill"]] + icon["orb"]
            + [icon["wave"]] + [icon["shade"]] * 3)

# The default theme's icon block names the drawing's own colours, except the two shadow tints
# the block folds into "shade".
old = colours(base)
old[-2:] = ["#0B1050", "#000A40"]
for c in old:
    if c.upper() not in svg.upper():
        sys.exit(f"{c} from the default theme's icon block is not in {svg_path}")
for tid, theme in by_id.items():
    if tid == data["default"]:
        continue
    new = colours(theme["icon"])
    if len(new) != len(old) or not all(re.fullmatch(r"#[0-9A-Fa-f]{6}", c) for c in new):
        sys.exit(f"{tid}: its icon block needs the default's shape, every colour as #RRGGBB")
    table = {o.upper(): n for o, n in zip(old, new)}
    text = re.sub(r"#[0-9A-Fa-f]{6}", lambda m: table.get(m.group(0).upper(), m.group(0)), svg)
    open(f"{out}/{tid}.svg", "w").write(text)
    print(tid)
PY
for svg in "$WORK"/themes/*.svg; do
  [ -e "$svg" ] || continue
  id=$(basename "$svg" .svg)
  render "$svg" "$WORK/themes/$id.png"
  sips -z 512 512 "$WORK/themes/$id.png" --out "$THEMES/Icons/$id.png" >/dev/null
  echo "Resources/Themes/Icons/$id.png"
done
for png in "$THEMES"/Icons/*.png; do
  [ -e "$png" ] || continue
  id=$(basename "$png" .png)
  [ -e "$WORK/themes/$id.svg" ] || { rm "$png"; echo "removed Resources/Themes/Icons/$id.png"; }
done
