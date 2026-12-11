#!/usr/bin/env sh
# Installs OpenGrind for the current Linux user (no root needed):
# downloads the matching x86_64 or aarch64 AppImage into ~/.local/bin/OpenGrind.AppImage,
# verifies exact byte size and SHA-256 against linux-update.json, and registers the desktop icon
# and opengrind:// URL handler in ~/.local/share/. Writable AppImages then self-update in place.
#
#   curl -fsSL https://github.com/opengrindhq/opengrind/releases/latest/download/install.sh | sh
#   sh install.sh --uninstall
#   sh install.sh --local-dir linux/build/release    # install from a local release build
set -eu

BASE_URL="${OPENGRIND_RELEASE_URL:-https://github.com/opengrindhq/opengrind/releases/latest/download}"
LOCAL_DIR=""
UNINSTALL=0

while [ $# -gt 0 ]; do
  case "$1" in
    --uninstall) UNINSTALL=1 ;;
    --base-url)
      [ $# -ge 2 ] || { echo "install.sh: --base-url requires a value" >&2; exit 2; }
      BASE_URL="${2%/}"
      shift
      ;;
    --local-dir)
      [ $# -ge 2 ] || { echo "install.sh: --local-dir requires a value" >&2; exit 2; }
      LOCAL_DIR="$2"
      shift
      ;;
    -h|--help)
      sed -n '2,9p' "$0"
      exit 0
      ;;
    *)
      echo "install.sh: unknown option '$1'" >&2
      exit 2
      ;;
  esac
  shift
done

BIN_DIR="${XDG_BIN_HOME:-$HOME/.local/bin}"
DATA_DIR="${XDG_DATA_HOME:-$HOME/.local/share}"
APPIMAGE_PATH="$BIN_DIR/OpenGrind.AppImage"
LINK_PATH="$BIN_DIR/opengrind"
DESKTOP_FILE="$DATA_DIR/applications/opengrind.desktop"

refresh_desktop() {
  if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q "$DATA_DIR/applications" 2>/dev/null || true
  fi
  if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t "$DATA_DIR/icons/hicolor" 2>/dev/null || true
  fi
}

if [ "$UNINSTALL" = 1 ]; then
  rm -f "$APPIMAGE_PATH" "$LINK_PATH" "$DESKTOP_FILE"
  for size in 16 24 32 48 64 128 256 512; do
    rm -f "$DATA_DIR/icons/hicolor/${size}x${size}/apps/opengrind.png"
  done
  refresh_desktop
  echo "Removed OpenGrind from $BIN_DIR and $DATA_DIR."
  echo "Your local data in ${XDG_DATA_HOME:-$HOME/.local/share}/opengrind was kept."
  exit 0
fi

case "$(uname -s)" in
  Linux) ;;
  *) echo "install.sh: Linux only (detected $(uname -s))" >&2; exit 1 ;;
esac

case "$(uname -m)" in
  x86_64|amd64) ARCH="x64"; AI_ARCH="x86_64" ;;
  aarch64|arm64) ARCH="arm64"; AI_ARCH="aarch64" ;;
  *) echo "install.sh: unsupported CPU architecture $(uname -m)" >&2; exit 1 ;;
esac

fetch_file() {
  src_url="$1"
  dst_file="$2"
  if command -v curl >/dev/null 2>&1; then
    curl -fsSL --proto '=https' --tlsv1.2 -o "$dst_file" "$src_url"
  elif command -v wget >/dev/null 2>&1; then
    wget -q -O "$dst_file" "$src_url"
  else
    echo "install.sh: curl or wget is required to download OpenGrind" >&2
    exit 1
  fi
}

parse_manifest() {
  manifest_path="$1"
  target_arch="$2"
  if command -v python3 >/dev/null 2>&1; then
    python3 - "$manifest_path" "$target_arch" <<'PY'
import json, sys
doc = json.load(open(sys.argv[1], "r", encoding="utf-8"))
payload = json.loads(doc["payload"])
arch = payload.get(sys.argv[2])
if not arch or "appimage" not in arch:
    raise SystemExit(f"install.sh: no {sys.argv[2]} AppImage in linux-update.json")
ai = arch["appimage"]
print(payload["version"])
print(ai["url"])
print(ai["size"])
print(ai["sha256"])
PY
  elif command -v jq >/dev/null 2>&1; then
    payload="$(jq -r '.payload' "$manifest_path")"
    printf '%s' "$payload" | jq -r --arg a "$target_arch" '
      .[$a].appimage // error("missing arch") |
      empty' >/dev/null
    printf '%s\n' "$(printf '%s' "$payload" | jq -r '.version')"
    printf '%s\n' "$(printf '%s' "$payload" | jq -r --arg a "$target_arch" '.[$a].appimage.url')"
    printf '%s\n' "$(printf '%s' "$payload" | jq -r --arg a "$target_arch" '.[$a].appimage.size')"
    printf '%s\n' "$(printf '%s' "$payload" | jq -r --arg a "$target_arch" '.[$a].appimage.sha256')"
  else
    echo "install.sh: python3 or jq is required to read linux-update.json" >&2
    exit 1
  fi
}

sha256_of() {
  if command -v sha256sum >/dev/null 2>&1; then
    sha256sum "$1" | awk '{print $1}'
  elif command -v shasum >/dev/null 2>&1; then
    shasum -a 256 "$1" | awk '{print $1}'
  else
    python3 - "$1" <<'PY'
import hashlib, sys
h = hashlib.sha256()
with open(sys.argv[1], "rb") as f:
    for chunk in iter(lambda: f.read(1024 * 1024), b""):
        h.update(chunk)
print(h.hexdigest())
PY
  fi
}

TMP_DIR="$(mktemp -d)"
PART_PATH=""
cleanup() {
  rm -rf "$TMP_DIR"
  [ -z "$PART_PATH" ] || rm -f "$PART_PATH"
}
trap cleanup EXIT

mkdir -p "$BIN_DIR" "$DATA_DIR/applications"
PART_PATH="$BIN_DIR/.OpenGrind.AppImage.part.$$"

VERSION=""
EXPECTED_SIZE=""
EXPECTED_SHA=""
APPIMAGE_URL=""

if [ -n "$LOCAL_DIR" ]; then
  if [ -f "$LOCAL_DIR/linux-update.json" ]; then
    INFO="$(parse_manifest "$LOCAL_DIR/linux-update.json" "$ARCH")"
    VERSION="$(printf '%s\n' "$INFO" | sed -n '1p')"
    APPIMAGE_URL="$(printf '%s\n' "$INFO" | sed -n '2p')"
    EXPECTED_SIZE="$(printf '%s\n' "$INFO" | sed -n '3p')"
    EXPECTED_SHA="$(printf '%s\n' "$INFO" | sed -n '4p')"
    LOCAL_AI="$LOCAL_DIR/$(basename "$APPIMAGE_URL")"
  else
    LOCAL_AI="$(find "$LOCAL_DIR" -maxdepth 1 -type f -name "OpenGrind-*-${AI_ARCH}.AppImage" | sort | tail -1)"
  fi
  [ -n "${LOCAL_AI:-}" ] && [ -f "$LOCAL_AI" ] || { echo "install.sh: no OpenGrind-*-${AI_ARCH}.AppImage found in $LOCAL_DIR" >&2; exit 1; }
  echo "Installing OpenGrind from $LOCAL_AI..."
  cp "$LOCAL_AI" "$PART_PATH"
else
  MANIFEST_FILE="$TMP_DIR/linux-update.json"
  echo "Checking latest OpenGrind release for Linux ($ARCH)..."
  fetch_file "${BASE_URL}/linux-update.json" "$MANIFEST_FILE"
  INFO="$(parse_manifest "$MANIFEST_FILE" "$ARCH")"
  VERSION="$(printf '%s\n' "$INFO" | sed -n '1p')"
  APPIMAGE_URL="$(printf '%s\n' "$INFO" | sed -n '2p')"
  EXPECTED_SIZE="$(printf '%s\n' "$INFO" | sed -n '3p')"
  EXPECTED_SHA="$(printf '%s\n' "$INFO" | sed -n '4p')"
  case "$APPIMAGE_URL" in
    https://*) ;;
    *) echo "install.sh: refusing non-HTTPS AppImage URL '$APPIMAGE_URL'" >&2; exit 1 ;;
  esac
  echo "Downloading OpenGrind $VERSION ($AI_ARCH)..."
  fetch_file "$APPIMAGE_URL" "$PART_PATH"
fi

if [ -n "$EXPECTED_SIZE" ]; then
  ACTUAL_SIZE="$(wc -c < "$PART_PATH" | tr -d ' ')"
  if [ "$ACTUAL_SIZE" != "$EXPECTED_SIZE" ]; then
    echo "install.sh: size mismatch (expected $EXPECTED_SIZE bytes, got $ACTUAL_SIZE)" >&2
    exit 1
  fi
fi

if [ -n "$EXPECTED_SHA" ]; then
  ACTUAL_SHA="$(sha256_of "$PART_PATH")"
  if [ "$ACTUAL_SHA" != "$EXPECTED_SHA" ]; then
    echo "install.sh: SHA-256 mismatch (expected $EXPECTED_SHA, got $ACTUAL_SHA)" >&2
    exit 1
  fi
fi

chmod 0755 "$PART_PATH"
mv -f "$PART_PATH" "$APPIMAGE_PATH"
PART_PATH=""
ln -sfn "$APPIMAGE_PATH" "$LINK_PATH"

# Extract hicolor icons from the AppImage when supported (silently skipped if FUSE/extraction isn't available).
EXTRACT_DIR="$TMP_DIR/extract"
mkdir -p "$EXTRACT_DIR"
if (cd "$EXTRACT_DIR" && APPIMAGE_EXTRACT_AND_RUN=1 "$APPIMAGE_PATH" --appimage-extract "usr/share/icons/hicolor" >/dev/null 2>&1); then
  if [ -d "$EXTRACT_DIR/squashfs-root/usr/share/icons/hicolor" ]; then
    for size in 16 24 32 48 64 128 256 512; do
      src_icon="$EXTRACT_DIR/squashfs-root/usr/share/icons/hicolor/${size}x${size}/apps/opengrind.png"
      if [ -f "$src_icon" ]; then
        mkdir -p "$DATA_DIR/icons/hicolor/${size}x${size}/apps"
        cp "$src_icon" "$DATA_DIR/icons/hicolor/${size}x${size}/apps/opengrind.png"
      fi
    done
  fi
fi

cat > "$DESKTOP_FILE" <<EOF
[Desktop Entry]
Type=Application
Name=OpenGrind
GenericName=Interview Practice
Comment=Practise interview questions locally with an editor, whiteboard, voice teacher, and mock interviewer
Exec=$APPIMAGE_PATH %u
TryExec=$APPIMAGE_PATH
Icon=opengrind
Terminal=false
Categories=Development;Education;
MimeType=x-scheme-handler/opengrind;
StartupWMClass=OpenGrind
EOF

refresh_desktop
if command -v xdg-mime >/dev/null 2>&1; then
  xdg-mime default opengrind.desktop x-scheme-handler/opengrind 2>/dev/null || true
fi

echo "Installed OpenGrind${VERSION:+ $VERSION} to $APPIMAGE_PATH"
echo "You can launch it from your application menu or run: opengrind"

case ":${PATH:-}:" in
  *":$BIN_DIR:"*) ;;
  *) echo "Note: add $BIN_DIR to your PATH to run 'opengrind' from a terminal." ;;
esac

if ! command -v bwrap >/dev/null 2>&1; then
  echo "Note: install 'bubblewrap' (e.g. sudo apt install bubblewrap) to run code inside OpenGrind's local sandbox."
fi
