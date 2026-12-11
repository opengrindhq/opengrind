#!/usr/bin/env bash
# Builds Linux release packages (.AppImage, .deb, and .tar.gz) for x64 or arm64 and optionally signs linux-update.json.
# Nothing is uploaded or published by this script.
#
#   linux/tools/package.sh                                   build for host arch natively into linux/build/release/
#   linux/tools/package.sh --arch x64|arm64                  target architecture (default: host)
#   linux/tools/package.sh --docker                          build inside pinned ubuntu:22.04 container (glibc 2.35 baseline)
#   linux/tools/package.sh --version 1.0.1                   override <Version> from linux/OpenGrind.App/OpenGrind.App.csproj
#   linux/tools/package.sh --out <dir>                       output directory (default: linux/build/release)
#   linux/tools/package.sh --base-url <https-url>            release download base URL for linux-update.json
#   linux/tools/package.sh --manifest-only <dir>             sign linux-update.json from existing artifacts in <dir>
#   linux/tools/package.sh --require-appimage                fail if appimagetool is unavailable instead of skipping AppImage
#   linux/tools/package.sh --require-deb                     fail if dpkg-deb is unavailable instead of skipping .deb
#
# Secrets (never printed, never committed, never written to tracked files or passed on docker argv):
#   OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET  injected into a temporary server.json passed via -p:ServerConfigPath
#   OPENGRIND_LINUX_UPDATE_KEY_B64          base64 Ed25519 private key (32-byte raw seed or PKCS#8 PEM) for linux-update.json
#   OPENGRIND_LINUX_UPDATE_KEY_ID           key id matching formats/server.json's linuxReleaseKeys
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$REPO_ROOT"

PY="$( [ -x "$REPO_ROOT/.venv/bin/python" ] && echo "$REPO_ROOT/.venv/bin/python" || command -v python3 )"

APPIMAGETOOL_VERSION="1.9.1"
APPIMAGETOOL_SHA256_X64="ed4ce84f0d9caff66f50bcca6ff6f35aae54ce8135408b3fa33abfc3cb384eb0"
APPIMAGETOOL_SHA256_ARM64="f0837e7448a0c1e4e650a93bb3e85802546e60654ef287576f46c71c126a9158"

host_arch() {
  case "$(uname -m)" in
    x86_64|amd64) echo "x64" ;;
    aarch64|arm64) echo "arm64" ;;
    *) echo "package.sh: unsupported Linux architecture $(uname -m)" >&2; exit 1 ;;
  esac
}

require_arg() {
  if [ "$1" -lt 2 ]; then
    echo "package.sh: option '$2' requires a value" >&2
    exit 2
  fi
}

ARCH="$(host_arch)"
VERSION="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' linux/OpenGrind.App/OpenGrind.App.csproj | head -1)"
OUT_DIR="$REPO_ROOT/linux/build/release"
USE_DOCKER=0
BASE_URL="${OPENGRIND_RELEASE_URL:-}"
MANIFEST_ONLY=""
REQUIRE_APPIMAGE=0
REQUIRE_DEB=0
NOTES="${OPENGRIND_RELEASE_NOTES:-}"

while [ $# -gt 0 ]; do
  case "$1" in
    --arch) require_arg $# "$1"; ARCH="$2"; shift ;;
    --x64) ARCH="x64" ;;
    --arm64) ARCH="arm64" ;;
    --version) require_arg $# "$1"; VERSION="${2#v}"; shift ;;
    --out) require_arg $# "$1"; OUT_DIR="$2"; shift ;;
    --docker) USE_DOCKER=1 ;;
    --native) USE_DOCKER=0 ;;
    --base-url) require_arg $# "$1"; BASE_URL="${2%/}"; shift ;;
    --manifest-only) require_arg $# "$1"; MANIFEST_ONLY="$2"; shift ;;
    --require-appimage) REQUIRE_APPIMAGE=1 ;;
    --require-deb) REQUIRE_DEB=1 ;;
    --notes) require_arg $# "$1"; NOTES="$2"; shift ;;
    -h|--help) sed -n 2,19p "$0"; exit 0 ;;
    *) echo "package.sh: unknown option '$1'" >&2; exit 2 ;;
  esac
  shift
done

[[ "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || { echo "package.sh: --version must be X.Y.Z (got '$VERSION')" >&2; exit 2; }

case "$ARCH" in
  x64) RID="linux-x64"; APPIMAGE_ARCH="x86_64"; DEB_ARCH="amd64"; DOCKER_PLATFORM="linux/amd64"; APPIMAGETOOL_SHA256="$APPIMAGETOOL_SHA256_X64" ;;
  arm64) RID="linux-arm64"; APPIMAGE_ARCH="aarch64"; DEB_ARCH="arm64"; DOCKER_PLATFORM="linux/arm64"; APPIMAGETOOL_SHA256="$APPIMAGETOOL_SHA256_ARM64" ;;
  *) echo "package.sh: --arch must be x64 or arm64 (got '$ARCH')" >&2; exit 2 ;;
esac

read_env_value() {
  local name="$1"
  if [ -n "${!name:-}" ]; then printf '%s' "${!name}"; return 0; fi
  if [ -n "${OPENGRIND_ENV_FILE:-}" ] && [ -f "$OPENGRIND_ENV_FILE" ]; then
    sed -n "s/^$name=//p" "$OPENGRIND_ENV_FILE" | tail -1 | sed "s/^['\"]//; s/['\"]$//" | tr -d '\r\n'
  fi
}

sign_manifest() {
  local dir="$1"
  [ -n "$BASE_URL" ] || { echo "package.sh: --base-url (or OPENGRIND_RELEASE_URL) is required to write linux-update.json" >&2; exit 1; }
  [[ "$BASE_URL" =~ ^https://[a-z0-9.-]+(/[A-Za-z0-9._~-]+)*$ ]] || { echo "package.sh: --base-url must be an https URL without trailing slash" >&2; exit 2; }
  local key_b64 key_id
  key_b64="$(read_env_value OPENGRIND_LINUX_UPDATE_KEY_B64)"
  key_id="$(read_env_value OPENGRIND_LINUX_UPDATE_KEY_ID)"
  [ -n "$key_b64" ] || { echo "package.sh: OPENGRIND_LINUX_UPDATE_KEY_B64 is not set" >&2; exit 1; }
  [ -n "$key_id" ] || { echo "package.sh: OPENGRIND_LINUX_UPDATE_KEY_ID is not set" >&2; exit 1; }
  [[ "$key_id" =~ ^[a-z0-9-]{1,20}$ ]] || { echo "package.sh: OPENGRIND_LINUX_UPDATE_KEY_ID must match ^[a-z0-9-]{1,20}$" >&2; exit 2; }

  OPENGRIND_SIGN_KEY_B64="$key_b64" \
  OPENGRIND_SIGN_KEY_ID="$key_id" \
  OPENGRIND_SIGN_DIR="$dir" \
  OPENGRIND_SIGN_VER="$VERSION" \
  OPENGRIND_SIGN_BASE="$BASE_URL" \
  OPENGRIND_SIGN_NOTES="$NOTES" \
  OPENGRIND_REPO_ROOT="$REPO_ROOT" \
  "$PY" - <<'PY'
import base64, datetime, hashlib, json, os, subprocess, sys, tempfile
from pathlib import Path

repo_root = Path(os.environ["OPENGRIND_REPO_ROOT"])
dir_path = Path(os.environ["OPENGRIND_SIGN_DIR"])
version = os.environ["OPENGRIND_SIGN_VER"]
base_url = os.environ["OPENGRIND_SIGN_BASE"].rstrip("/")
key_id = os.environ["OPENGRIND_SIGN_KEY_ID"]
key_b64 = os.environ["OPENGRIND_SIGN_KEY_B64"].strip()
notes = os.environ.get("OPENGRIND_SIGN_NOTES", "").strip()

def artifact(path: Path):
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return {
        "url": f"{base_url}/{path.name}",
        "size": path.stat().st_size,
        "sha256": h.hexdigest(),
    }

payload = {
    "version": version,
    "published": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
}
if notes:
    payload["notes"] = notes[:280]

for arch, ai_arch, deb_arch in (("x64", "x86_64", "amd64"), ("arm64", "aarch64", "arm64")):
    ai = dir_path / f"OpenGrind-{version}-{ai_arch}.AppImage"
    tb = dir_path / f"OpenGrind-{version}-linux-{arch}.tar.gz"
    deb = dir_path / f"OpenGrind-{version}-{deb_arch}.deb"
    if ai.is_file() and tb.is_file():
        entry = {"appimage": artifact(ai), "tarball": artifact(tb)}
        if deb.is_file():
            entry["deb"] = artifact(deb)
        payload[arch] = entry

if "x64" not in payload and "arm64" not in payload:
    raise SystemExit(f"package.sh: no complete (AppImage + tar.gz) pair found in {dir_path} for version {version}")

payload_str = json.dumps(payload, separators=(",", ":"))
msg = ("opengrind-linux-update-v1\n" + payload_str).encode("utf-8")

raw_key = base64.b64decode(key_b64)
with tempfile.TemporaryDirectory() as td:
    td = Path(td)
    priv_pem = td / "key.pem"
    pub_der = td / "pub.der"
    msg_file = td / "msg.bin"
    sig_file = td / "sig.bin"
    if b"BEGIN PRIVATE KEY" in raw_key:
        priv_pem.write_bytes(raw_key)
    elif len(raw_key) == 32:
        der = bytes.fromhex("302e020100300506032b657004220420") + raw_key
        b64_der = base64.encodebytes(der).decode("ascii")
        priv_pem.write_text(f"-----BEGIN PRIVATE KEY-----\n{b64_der}-----END PRIVATE KEY-----\n")
    else:
        raise SystemExit("package.sh: OPENGRIND_LINUX_UPDATE_KEY_B64 must be a base64 32-byte seed or PKCS#8 PEM")
    os.chmod(priv_pem, 0o600)
    subprocess.run(["openssl", "pkey", "-in", str(priv_pem), "-pubout", "-outform", "DER", "-out", str(pub_der)], check=True)
    derived_pub_b64 = base64.b64encode(pub_der.read_bytes()[-32:]).decode("ascii")
    msg_file.write_bytes(msg)
    subprocess.run(["openssl", "pkeyutl", "-sign", "-inkey", str(priv_pem), "-rawin", "-in", str(msg_file), "-out", str(sig_file)], check=True)
    sig_b64 = base64.b64encode(sig_file.read_bytes()).decode("ascii")

server_cfg = json.loads((repo_root / "formats/server.json").read_text())
release_keys = server_cfg.get("linuxReleaseKeys") or {}
if release_keys:
    if key_id not in release_keys:
        raise SystemExit(f"package.sh: key id '{key_id}' is not listed in formats/server.json linuxReleaseKeys")
    if release_keys[key_id] != derived_pub_b64:
        raise SystemExit(f"package.sh: private key does not match public key '{key_id}' in formats/server.json")

manifest = {"payload": payload_str, "key": key_id, "sig": sig_b64}

try:
    sys.path.insert(0, str(repo_root / "jobs/verify"))
    import formats
    errs = formats.linux_update_problems(manifest, {key_id: derived_pub_b64})
    if errs:
        raise SystemExit(f"package.sh: generated linux-update.json failed schema verification: {errs}")
except ModuleNotFoundError:
    pass

out_file = dir_path / "linux-update.json"
out_file.write_text(json.dumps(manifest, indent=2) + "\n")
print(f"package.sh: wrote signed {out_file}")
PY
  unset key_b64
}

if [ -n "$MANIFEST_ONLY" ]; then
  sign_manifest "$MANIFEST_ONLY"
  exit 0
fi

if [ "$USE_DOCKER" = 1 ]; then
  command -v docker >/dev/null || { echo "package.sh: --docker requires docker on PATH" >&2; exit 1; }
  mkdir -p "$OUT_DIR"
  OUT_ABS="$(cd "$OUT_DIR" && pwd)"
  docker_google_secret="$(read_env_value OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET)"
  docker_update_key="$(read_env_value OPENGRIND_LINUX_UPDATE_KEY_B64)"
  docker_update_key_id="$(read_env_value OPENGRIND_LINUX_UPDATE_KEY_ID)"
  export OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET="$docker_google_secret"
  export OPENGRIND_LINUX_UPDATE_KEY_B64="$docker_update_key"
  export OPENGRIND_LINUX_UPDATE_KEY_ID="$docker_update_key_id"
  export OPENGRIND_RELEASE_URL="$BASE_URL"
  export OPENGRIND_RELEASE_NOTES="$NOTES"
  unset docker_google_secret docker_update_key docker_update_key_id

  echo "package.sh: building $RID inside pinned ubuntu:22.04 container..."
  docker run --rm --platform "$DOCKER_PLATFORM" \
    -v "$REPO_ROOT:/src:ro" \
    -v "$OUT_ABS:/out" \
    -e OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET \
    -e OPENGRIND_LINUX_UPDATE_KEY_B64 \
    -e OPENGRIND_LINUX_UPDATE_KEY_ID \
    -e OPENGRIND_RELEASE_URL \
    -e OPENGRIND_RELEASE_NOTES \
    ubuntu:22.04 bash -c '
      set -euo pipefail
      arch="$1"; version="$2"; ai_arch="$3"; ai_ver="$4"; ai_sha="$5"; req_ai="$6"; req_deb="$7"
      export DEBIAN_FRONTEND=noninteractive
      apt-get update -qq
      apt-get install -y -qq curl ca-certificates git python3 openssl dpkg-dev g++ pkg-config libwebrtc-audio-processing-dev libicu70 libfontconfig1 libice6 libsm6 libx11-6 libxext6 libxrender1 libxrandr2 libxi6 libxcursor1 libgl1 libpulse0 libsecret-1-0 file
      curl -fsSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0 --install-dir /usr/local/dotnet
      export DOTNET_ROOT=/usr/local/dotnet PATH="/usr/local/dotnet:$PATH"
      curl -fsSL -o /tmp/appimagetool "https://github.com/AppImage/appimagetool/releases/download/${ai_ver}/appimagetool-${ai_arch}.AppImage"
      printf "%s  %s\n" "$ai_sha" /tmp/appimagetool | sha256sum -c -
      chmod +x /tmp/appimagetool
      export APPIMAGETOOL=/tmp/appimagetool
      work="$(mktemp -d)"
      cp -a /src/. "$work/"
      cd "$work"
      extra=()
      [ "$req_ai" != 1 ] || extra+=(--require-appimage)
      [ "$req_deb" != 1 ] || extra+=(--require-deb)
      exec linux/tools/package.sh --native --arch "$arch" --version "$version" --out /out "${extra[@]}"
    ' -- "$ARCH" "$VERSION" "$APPIMAGE_ARCH" "$APPIMAGETOOL_VERSION" "$APPIMAGETOOL_SHA256" "$REQUIRE_APPIMAGE" "$REQUIRE_DEB"
  exit 0
fi

# Stage a temporary server.json inside STAGE_ROOT (chmod 600) so tracked formats/server.json is never mutated.
STAGE_ROOT="$(mktemp -d)"
cleanup() {
  rm -rf "$STAGE_ROOT"
}
trap cleanup EXIT

STAGE_SERVER_JSON="$STAGE_ROOT/server.json"
cp "$REPO_ROOT/formats/server.json" "$STAGE_SERVER_JSON"
chmod 600 "$STAGE_SERVER_JSON"

google_secret="$(read_env_value OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET)"
if [ -n "$google_secret" ]; then
  GOOGLE_SECRET_TMP="$google_secret" "$PY" - "$STAGE_SERVER_JSON" <<'PY'
import json, os, sys
from pathlib import Path
p = Path(sys.argv[1])
data = json.loads(p.read_text())
data["googleDesktopClientSecret"] = os.environ["GOOGLE_SECRET_TMP"]
p.write_text(json.dumps(data, indent=2) + "\n")
PY
else
  echo "package.sh: no OPENGRIND_GOOGLE_DESKTOP_CLIENT_SECRET: packaged build will omit Google sign-in secret" >&2
fi
unset google_secret

if [ ! -f "$REPO_ROOT/mac/Sources/OpenGrindCore/Resources/Prompts/learn-walk.md" ]; then
  echo "package.sh: missing mac/Sources/OpenGrindCore/Resources/Prompts/*.md (if using git sparse-checkout, add 'mac/Sources/OpenGrindCore/Resources/Prompts')" >&2
  exit 1
fi

PUBLISH_DIR="$STAGE_ROOT/publish"
echo "package.sh: publishing OpenGrind $VERSION ($RID)..."
DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 dotnet publish "$REPO_ROOT/linux/OpenGrind.App/OpenGrind.App.csproj" \
  -c Release \
  -r "$RID" \
  --self-contained true \
  -p:PublishReadyToRun=true \
  -p:Version="$VERSION" \
  -p:ServerConfigPath="$STAGE_SERVER_JSON" \
  -p:DebugType=none \
  -p:DebugSymbols=false \
  -o "$PUBLISH_DIR"

# Verify critical payloads landed in the published directory.
for required in OpenGrind libcef.so icudtl.dat locales Resources/Editor Resources/Board Assets/Fonts Assets/Icons; do
  [ -e "$PUBLISH_DIR/$required" ] || { echo "package.sh: missing required runtime payload '$required' in $PUBLISH_DIR" >&2; exit 1; }
done
if ! find "$PUBLISH_DIR" -maxdepth 4 -name 'libonnxruntime*.so*' | grep -q .; then
  echo "package.sh: missing libonnxruntime.so in $PUBLISH_DIR" >&2
  exit 1
fi
chmod +x "$PUBLISH_DIR/OpenGrind"

# Bundle optional WebRTC software echo canceller (used when PipeWire/PulseAudio has no server-side AEC on speakers).
if [ -x "$REPO_ROOT/linux/native/aec/build.sh" ] && command -v pkg-config >/dev/null 2>&1 && pkg-config --exists webrtc-audio-processing; then
  "$REPO_ROOT/linux/native/aec/build.sh" "$PUBLISH_DIR"
elif [ -f "$REPO_ROOT/linux/native/aec/build/libopengrind_aec.so" ]; then
  cp "$REPO_ROOT/linux/native/aec/build/libopengrind_aec.so" "$PUBLISH_DIR/libopengrind_aec.so"
fi

mkdir -p "$OUT_DIR"
cp "$REPO_ROOT/linux/tools/install.sh" "$OUT_DIR/install.sh"
chmod +x "$OUT_DIR/install.sh"

# 1. Tarball (.tar.gz) with launcher wrapper setting OPENGRIND_PACKAGED=1 and Freedesktop assets.
TAR_STAGE="$STAGE_ROOT/OpenGrind-${VERSION}-linux-${ARCH}"
mkdir -p "$TAR_STAGE/bin" "$TAR_STAGE/share/applications"
cp -a "$PUBLISH_DIR/." "$TAR_STAGE/bin/"
sed 's/^Exec=OpenGrind %u$/Exec=opengrind %u/' "$REPO_ROOT/linux/OpenGrind.App/Assets/opengrind.desktop" > "$TAR_STAGE/share/applications/opengrind.desktop"
for size in 16 24 32 48 64 128 256 512; do
  icon="$REPO_ROOT/linux/OpenGrind.App/Assets/Icons/opengrind-${size}.png"
  if [ -f "$icon" ]; then
    mkdir -p "$TAR_STAGE/share/icons/hicolor/${size}x${size}/apps"
    cp "$icon" "$TAR_STAGE/share/icons/hicolor/${size}x${size}/apps/opengrind.png"
  fi
done
cat > "$TAR_STAGE/opengrind" <<'EOF'
#!/usr/bin/env bash
HERE="$(cd "$(dirname "$0")" && pwd)"
export OPENGRIND_PACKAGED=1
exec "$HERE/bin/OpenGrind" "$@"
EOF
chmod +x "$TAR_STAGE/opengrind"

TAR_OUT="$OUT_DIR/OpenGrind-${VERSION}-linux-${ARCH}.tar.gz"
tar -C "$STAGE_ROOT" -czf "$TAR_OUT" "OpenGrind-${VERSION}-linux-${ARCH}"
echo "package.sh: wrote $TAR_OUT ($(du -h "$TAR_OUT" | cut -f1))"

# 2. AppImage (using appimagetool when available).
APPDIR="$STAGE_ROOT/OpenGrind.AppDir"
mkdir -p "$APPDIR/usr/bin" "$APPDIR/usr/share/applications"
cp -a "$PUBLISH_DIR/." "$APPDIR/usr/bin/"
cp "$REPO_ROOT/linux/OpenGrind.App/Assets/opengrind.desktop" "$APPDIR/opengrind.desktop"
cp "$REPO_ROOT/linux/OpenGrind.App/Assets/opengrind.desktop" "$APPDIR/usr/share/applications/opengrind.desktop"
cp "$REPO_ROOT/linux/OpenGrind.App/Assets/Icons/opengrind-256.png" "$APPDIR/opengrind.png"
for size in 16 24 32 48 64 128 256 512; do
  icon="$REPO_ROOT/linux/OpenGrind.App/Assets/Icons/opengrind-${size}.png"
  if [ -f "$icon" ]; then
    mkdir -p "$APPDIR/usr/share/icons/hicolor/${size}x${size}/apps"
    cp "$icon" "$APPDIR/usr/share/icons/hicolor/${size}x${size}/apps/opengrind.png"
  fi
done
cat > "$APPDIR/AppRun" <<'EOF'
#!/usr/bin/env bash
HERE="$(cd "$(dirname "$0")" && pwd)"
export OPENGRIND_PACKAGED=1
exec "$HERE/usr/bin/OpenGrind" "$@"
EOF
chmod +x "$APPDIR/AppRun"

APPIMAGETOOL="${APPIMAGETOOL:-$(command -v appimagetool || true)}"
APPIMAGE_OUT="$OUT_DIR/OpenGrind-${VERSION}-${APPIMAGE_ARCH}.AppImage"
if [ -n "$APPIMAGETOOL" ] && [ -x "$APPIMAGETOOL" ]; then
  ARCH="$APPIMAGE_ARCH" APPIMAGE_EXTRACT_AND_RUN=1 "$APPIMAGETOOL" --no-appstream "$APPDIR" "$APPIMAGE_OUT"
  chmod +x "$APPIMAGE_OUT"
  echo "package.sh: wrote $APPIMAGE_OUT ($(du -h "$APPIMAGE_OUT" | cut -f1))"
elif [ "$REQUIRE_APPIMAGE" = 1 ]; then
  echo "package.sh: appimagetool not found (set APPIMAGETOOL or install appimagetool)" >&2
  exit 1
else
  echo "package.sh: appimagetool not on PATH; skipped AppImage (tarball created at $TAR_OUT)" >&2
fi

# 3. Debian/Ubuntu package (.deb) installing to /opt/opengrind + /usr/bin/opengrind + desktop icon & MIME handler.
DEB_OUT="$OUT_DIR/OpenGrind-${VERSION}-${DEB_ARCH}.deb"
if command -v dpkg-deb >/dev/null 2>&1; then
  DEB_ROOT="$STAGE_ROOT/deb"
  mkdir -p "$DEB_ROOT/DEBIAN" "$DEB_ROOT/opt/opengrind/bin" "$DEB_ROOT/usr/bin" "$DEB_ROOT/usr/share/applications"
  cp -a "$PUBLISH_DIR/." "$DEB_ROOT/opt/opengrind/bin/"
  chmod -R a+rX "$DEB_ROOT/opt/opengrind"
  sed 's|^Exec=OpenGrind %u$|Exec=/usr/bin/opengrind %u|' "$REPO_ROOT/linux/OpenGrind.App/Assets/opengrind.desktop" > "$DEB_ROOT/usr/share/applications/opengrind.desktop"
  for size in 16 24 32 48 64 128 256 512; do
    icon="$REPO_ROOT/linux/OpenGrind.App/Assets/Icons/opengrind-${size}.png"
    if [ -f "$icon" ]; then
      mkdir -p "$DEB_ROOT/usr/share/icons/hicolor/${size}x${size}/apps"
      cp "$icon" "$DEB_ROOT/usr/share/icons/hicolor/${size}x${size}/apps/opengrind.png"
    fi
  done
  cat > "$DEB_ROOT/usr/bin/opengrind" <<'EOF'
#!/usr/bin/env sh
export OPENGRIND_PACKAGED=1
exec /opt/opengrind/bin/OpenGrind "$@"
EOF
  chmod 0755 "$DEB_ROOT/usr/bin/opengrind"
  INSTALLED_KB="$(du -sk "$DEB_ROOT/opt" "$DEB_ROOT/usr" | awk '{s+=$1} END {print s}')"
  cat > "$DEB_ROOT/DEBIAN/control" <<EOF
Package: opengrind
Version: ${VERSION}
Section: devel
Priority: optional
Architecture: ${DEB_ARCH}
Installed-Size: ${INSTALLED_KB}
Depends: bubblewrap, libfontconfig1, libice6, libsm6, libx11-6, libxext6, libxrender1, libxrandr2, libxi6, libxcursor1, libxcomposite1, libxdamage1, libxfixes3, libxkbcommon0, libgl1, libdrm2, libgbm1, libnss3, libnspr4, libpango-1.0-0, libcairo2, libpulse0, libsecret-1-0, libasound2t64 | libasound2, libatk1.0-0t64 | libatk1.0-0, libatk-bridge2.0-0t64 | libatk-bridge2.0-0, libatspi2.0-0t64 | libatspi2.0-0, libcups2t64 | libcups2
Recommends: libwebrtc-audio-processing1, speech-dispatcher | espeak-ng
Maintainer: OpenGrind <maintainers@opengrind.dev>
Homepage: https://opengrind.dev
Description: Practise interview questions locally
 Free, open-source interview practice desktop app with a local sandboxed
 code runner, whiteboard, voice teacher, and mock interviewer.
EOF
  cat > "$DEB_ROOT/DEBIAN/postinst" <<'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
  update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
  gtk-update-icon-cache -q -t /usr/share/icons/hicolor || true
fi
EOF
  cat > "$DEB_ROOT/DEBIAN/postrm" <<'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
  update-desktop-database -q /usr/share/applications || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
  gtk-update-icon-cache -q -t /usr/share/icons/hicolor || true
fi
EOF
  chmod 0755 "$DEB_ROOT/DEBIAN/postinst" "$DEB_ROOT/DEBIAN/postrm"
  dpkg-deb -Zgzip --root-owner-group --build "$DEB_ROOT" "$DEB_OUT" >/dev/null
  echo "package.sh: wrote $DEB_OUT ($(du -h "$DEB_OUT" | cut -f1))"
elif [ "$REQUIRE_DEB" = 1 ]; then
  echo "package.sh: dpkg-deb not found (install dpkg)" >&2
  exit 1
else
  echo "package.sh: dpkg-deb not on PATH; skipped .deb package" >&2
fi

if [ -n "$BASE_URL" ] && [ -n "$(read_env_value OPENGRIND_LINUX_UPDATE_KEY_B64)" ] && [ -n "$(read_env_value OPENGRIND_LINUX_UPDATE_KEY_ID)" ]; then
  sign_manifest "$OUT_DIR"
fi
