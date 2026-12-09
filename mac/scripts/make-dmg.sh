#!/bin/bash
# Makes OpenGrind's DMG from a built app: the app and a link to Applications, in a window with the picture and icon
# places of scripts/app/dmg/, and the disk's own icon. It doesn't sign; release.sh signs and notarizes the DMG after.
#
#   scripts/make-dmg.sh APP DMG
#
# dmgbuild writes the window's layout itself, with no Finder, so it works on a Mac nobody is logged in to. It is installed
# once into build/dmgbuild/, at the version pinned here, with the newest Python 3.11 or later on the PATH.
# The picture and the disk icon are made by make-dmg-art.sh.
set -euo pipefail
cd "$(dirname "$0")/.."
APP="${1:?usage: make-dmg.sh APP DMG}"; DMG="${2:?usage: make-dmg.sh APP DMG}"
[ -d "$APP" ] || { echo "make-dmg: no app at $APP" >&2; exit 1; }
VENV=build/dmgbuild
PIN="dmgbuild==2.0.0"
if ! "$VENV/bin/python" -m pip show dmgbuild 2>/dev/null | grep -qx "Version: ${PIN#*==}"; then
  PY=""
  for p in python3.14 python3.13 python3.12 python3.11 python3; do
    command -v "$p" >/dev/null && "$p" -c 'import sys; sys.exit(sys.version_info < (3, 11))' && { PY="$p"; break; }
  done
  [ -n "$PY" ] || { echo "make-dmg: dmgbuild needs Python 3.11 or later (brew install python)" >&2; exit 1; }
  rm -rf "$VENV"; "$PY" -m venv "$VENV"
  "$VENV/bin/python" -m pip install --quiet --disable-pip-version-check "$PIN"
fi
mkdir -p "$(dirname "$DMG")"
rm -f "$DMG"
"$VENV/bin/dmgbuild" -s scripts/app/dmg/dmg-settings.py -D app="$APP" -D art=scripts/app/dmg "OpenGrind" "$DMG"
