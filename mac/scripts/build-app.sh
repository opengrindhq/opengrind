#!/bin/bash
# Builds OpenGrind.app from the Swift package.
#   scripts/build-app.sh            release build into build/OpenGrind.app
#   CONFIG=debug scripts/build-app.sh
#   SIGN_ID="Apple Development: …" scripts/build-app.sh   sign with a stable identity
#   VERSION=0.2.0 scripts/build-app.sh                    the version to stamp, instead of the one git describes
#   PROVISIONING_PROFILE=~/…/OpenGrind.provisionprofile    with a Developer ID identity: embed the profile and turn on Associated
#                                                         Domains, so https://opengrind.dev links open the app (docs/releasing.md)
# A release for other people is scripts/release.sh, which runs this with the Developer ID identity.
set -euo pipefail
cd "$(dirname "$0")/.."

CONFIG="${CONFIG:-release}"
# The servers accept only a version of three numbers (mac/X.Y.Z), so a build is stamped with the nearest release tag's version
# (the commit count after it is dropped), else 0.1.0 while there are no tags. The commit goes in its own Info.plist key.
COMMIT="$(git rev-parse --short HEAD 2>/dev/null || true)"
if [ -z "${VERSION:-}" ]; then
  VERSION="$(git describe --tags --abbrev=0 --match 'v[0-9]*' 2>/dev/null || true)"
fi
VERSION="${VERSION#v}"
[[ "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || VERSION=0.1.0
# Sparkle compares CFBundleVersion. A release's is its own version, so it never depends on how many commits a repository has
# (a fresh public repository starts the count again); any other build's is the commit count.
if git describe --exact-match --tags --match "v$VERSION" >/dev/null 2>&1; then BUILD="$VERSION"
else BUILD="$(git rev-list --count HEAD 2>/dev/null || echo 1)"; fi

# Swift packages only bundle files inside the package, so the app's server.json is a copy.
cmp -s ../formats/server.json Sources/OpenGrindSession/Resources/server.json || {
  echo "Sources/OpenGrindSession/Resources/server.json differs from formats/server.json: copy it" >&2; exit 1; }

# The shard set the app starts from (signed pointer and shards), so the first launch opens every page with no network.
scripts/bundle-shards.sh --live

swift build -c "$CONFIG" --product OpenGrindApp
BIN="$(swift build -c "$CONFIG" --show-bin-path)"

APP="build/OpenGrind.app"
rm -rf "$APP"
mkdir -p "$APP/Contents/MacOS" "$APP/Contents/Resources" "$APP/Contents/Frameworks"
cp "$BIN/OpenGrindApp" "$APP/Contents/MacOS/OpenGrind"

# SwiftPM resource bundles. The generated Bundle.module accessor looks in
# Bundle.main.resourceURL first, i.e. Contents/Resources.
for bundle in "$BIN"/*.bundle; do
  [ -e "$bundle" ] || continue
  cp -R "$bundle" "$APP/Contents/Resources/"
done

# Sparkle is the one dynamic framework. ditto keeps its symlinks. The binary finds it through Contents/Frameworks, and the
# build folder's own paths (which name this Mac's user) are taken out of the binary.
ditto "$BIN/Sparkle.framework" "$APP/Contents/Frameworks/Sparkle.framework"
EXE="$APP/Contents/MacOS/OpenGrind"
otool -l "$EXE" | awk '/LC_RPATH/{r=1} r&&/ path /{print $2; r=0}' | while read -r rpath; do
  case "$rpath" in /*) install_name_tool -delete_rpath "$rpath" "$EXE" ;; esac
done
LOADS="$(otool -l "$EXE")"  # read whole first: grep -q closing the pipe early would fail under pipefail
grep -q "path @executable_path/../Frameworks " <<<"$LOADS" || install_name_tool -add_rpath @executable_path/../Frameworks "$EXE"

# The GitHub OAuth app's client id for "Sign in with GitHub" (public, not a secret).
CLIENT_ID="${OPENGRIND_GITHUB_CLIENT_ID:-$(plutil -extract githubClientId raw ../formats/server.json 2>/dev/null || true)}"
sed -e "s/__VERSION__/$VERSION/" -e "s/__BUILD__/$BUILD/" -e "s/__GITHUB_CLIENT_ID__/$CLIENT_ID/" scripts/app/Info.plist > "$APP/Contents/Info.plist"
[ -f scripts/app/AppIcon.icns ] && cp scripts/app/AppIcon.icns "$APP/Contents/Resources/"

# The Dock tile plug-in (dock/): shows the chosen colour theme's icon in the Dock while the app is closed.
# Built for the same architectures as the app's binary.
DOCK="$APP/Contents/PlugIns/OpenGrindDockTile.docktileplugin"
mkdir -p "$DOCK/Contents/MacOS"
ARCHS=()
for arch in $(lipo -archs "$EXE"); do ARCHS+=(-arch "$arch"); done
clang -fobjc-arc -bundle -O2 -mmacosx-version-min=26.0 "${ARCHS[@]}" -framework AppKit \
  dock/OpenGrindDockTile.m -o "$DOCK/Contents/MacOS/OpenGrindDockTile"
sed -e "s/__VERSION__/$VERSION/" -e "s/__BUILD__/$BUILD/" dock/Info.plist > "$DOCK/Contents/Info.plist"
# A build that is not exactly on a release tag is a development build: the app shows it no update screens and never starts
# the updater (AppModel.isDevelopmentBuild). A release is built from its tag, so it never carries the mark.
plutil -replace OpenGrindCommit -string "$COMMIT" "$APP/Contents/Info.plist"
git describe --exact-match --tags --match 'v[0-9]*' >/dev/null 2>&1 || plutil -replace OpenGrindDevelopmentBuild -bool YES "$APP/Contents/Info.plist"

# Ad-hoc signature unless a stable identity is given. Microphone permission is tied to
# the signature, so ad-hoc builds may ask for it again after each rebuild.
# Signed from the inside out, as Sparkle's documentation asks, all with the hardened runtime. A real identity also gets a
# secure timestamp, which notarization requires.
ID="${SIGN_ID:--}"
ENTITLEMENTS=scripts/app/OpenGrind.entitlements
if [ "$ID" = - ]; then
  STAMP=(--timestamp=none)
  # The hardened runtime loads only frameworks signed by the app's own team, and an ad-hoc signature has no team, so an
  # ad-hoc build couldn't load Sparkle. Only ad-hoc builds turn that check off; a Developer ID build keeps it.
  ENTITLEMENTS="$(mktemp -t opengrind-entitlements)"
  cp scripts/app/OpenGrind.entitlements "$ENTITLEMENTS"
  /usr/libexec/PlistBuddy -c "Add :com.apple.security.cs.disable-library-validation bool true" "$ENTITLEMENTS"
else
  STAMP=(--timestamp)
fi
# Associated Domains (web links that open the app) needs a Developer ID provisioning profile that has the capability, embedded in
# the app, and the entitlements it grants. Without one the build has none, and opengrind:// links still work.
if [ -n "${PROVISIONING_PROFILE:-}" ]; then
  [ "$ID" != - ] || { echo "PROVISIONING_PROFILE needs a Developer ID identity (SIGN_ID)" >&2; exit 1; }
  PROFILE_PLIST="$(mktemp -t opengrind-profile)"
  security cms -D -i "$PROVISIONING_PROFILE" > "$PROFILE_PLIST"
  granted() { /usr/libexec/PlistBuddy -c "Print :Entitlements:$1" "$PROFILE_PLIST"; }
  APP_ID="$(granted com.apple.application-identifier)"
  TEAM="$(granted com.apple.developer.team-identifier)"
  [ "$APP_ID" = "$TEAM.com.dev.opengrind" ] || { echo "the profile is for $APP_ID, not $TEAM.com.dev.opengrind" >&2; exit 1; }
  granted com.apple.developer.associated-domains >/dev/null || { echo "the profile has no Associated Domains capability" >&2; exit 1; }
  cp "$PROVISIONING_PROFILE" "$APP/Contents/embedded.provisionprofile"
  [ "$ENTITLEMENTS" != scripts/app/OpenGrind.entitlements ] || { ENTITLEMENTS="$(mktemp -t opengrind-entitlements)"; cp scripts/app/OpenGrind.entitlements "$ENTITLEMENTS"; }
  /usr/libexec/PlistBuddy -c "Add :com.apple.application-identifier string $APP_ID" \
    -c "Add :com.apple.developer.team-identifier string $TEAM" \
    -c "Add :com.apple.developer.associated-domains array" \
    -c "Add :com.apple.developer.associated-domains:0 string applinks:opengrind.dev" "$ENTITLEMENTS"
  rm -f "$PROFILE_PLIST"
fi
sign() { codesign --force --options runtime "${STAMP[@]}" --sign "$ID" "$@"; }
FW="$APP/Contents/Frameworks/Sparkle.framework"
sign "$FW/Versions/B/XPCServices/Installer.xpc"
sign --preserve-metadata=entitlements "$FW/Versions/B/XPCServices/Downloader.xpc"
sign "$FW/Versions/B/Autoupdate"
sign "$FW/Versions/B/Updater.app"
sign "$FW"
sign "$DOCK"
sign --entitlements "$ENTITLEMENTS" "$APP"
[ "$ENTITLEMENTS" = scripts/app/OpenGrind.entitlements ] || rm -f "$ENTITLEMENTS"
codesign --verify --deep --strict "$APP"

echo "Built $APP ($CONFIG, $VERSION build $BUILD)"
