#!/bin/bash
# Builds a release of OpenGrind for other people's Macs: the app signed with the Developer ID identity and
# the hardened runtime, notarized and stapled; a DMG of it, signed, notarized and stapled; and Sparkle's appcast for it,
# signed with the update key. Nothing is uploaded: it ends by printing what to publish and how.
#
#   scripts/release.sh --dry-run [--version X.Y.Z]   everything but the Developer ID signature and notarization: an ad-hoc
#                                                    signed app and DMG, and the appcast if the update key is in the Keychain.
#                                                    Needs no certificate and no Apple account. The version defaults to
#                                                    jobs/publish/apps.json's latest.
#   scripts/release.sh                               the real release, from a clean checkout at the tag v<version>.
#
# The real release needs, from the environment:
#   OPENGRIND_SIGN_IDENTITY       the identity's name, "Developer ID Application: <name> (<team id>)", in the login Keychain
#   OPENGRIND_NOTARY_PROFILE      the notarytool profile saved with `xcrun notarytool store-credentials <profile> …`
#   OPENGRIND_RELEASE_URL         where this release's files will be downloaded from, with no trailing slash
#                                 (for GitHub releases, https://github.com/<owner>/<repo>/releases/download/v<version>)
# and optionally:
#   OPENGRIND_ROLLOUT_SECONDS     Sparkle's phased rollout interval, in seconds (default 0: every Mac is offered it at once;
#                                 86400 offers it to a seventh of the Macs a day)
#   OPENGRIND_SPARKLE_ACCOUNT     the Keychain account of the update key (default opengrind)
#   OPENGRIND_PROVISIONING_PROFILE  a Developer ID provisioning profile with Associated Domains: https://opengrind.dev links then
#                                 open the app (without it, only opengrind:// links do)
#
# Output goes to build/release/: OpenGrind-<version>.dmg and appcast.xml. The folder is kept between releases, so the
# appcast keeps the last few versions and their deltas. A dry run writes to build/release-dry-run/, emptied each time.
set -euo pipefail
cd "$(dirname "$0")/.."

DRY=0
VERSION=""
while [ $# -gt 0 ]; do
  case "$1" in
    --dry-run) DRY=1 ;;
    --version) VERSION="${2:?--version needs X.Y.Z}"; shift ;;
    *) sed -n 2,26p "$0"; exit 2 ;;
  esac
  shift
done

fail() { echo "release: $*" >&2; exit 1; }
SPARKLE_BIN=".build/artifacts/sparkle/Sparkle/bin"
ACCOUNT="${OPENGRIND_SPARKLE_ACCOUNT:-opengrind}"
ROLLOUT="${OPENGRIND_ROLLOUT_SECONDS:-0}"
OUT="build/release"; [ "$DRY" = 0 ] || OUT="build/release-dry-run"  # a dry run never writes beside the real feed
APP="build/OpenGrind.app"

# --- Everything that can be checked before the build is checked first, so a missing piece fails in seconds, not after it.
if [ -z "$VERSION" ]; then
  if [ "$DRY" = 1 ]; then VERSION="$(plutil -extract mac.latest raw ../jobs/publish/apps.json)"
  else VERSION="$(git describe --exact-match --tags --match 'v[0-9]*' 2>/dev/null || true)"; VERSION="${VERSION#v}"; fi
fi
[[ "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || fail "no version: check out the tag v<X.Y.Z> (or give --version with --dry-run)"
[[ "$ROLLOUT" =~ ^[0-9]+$ ]] || fail "OPENGRIND_ROLLOUT_SECONDS must be a whole number of seconds"
DMG="$OUT/OpenGrind-$VERSION.dmg"

if [ "$DRY" = 0 ]; then
  [ -n "${OPENGRIND_SIGN_IDENTITY:-}" ] || fail "OPENGRIND_SIGN_IDENTITY is not set: the 'Developer ID Application: … (TEAM)' identity to sign with"
  [ -n "${OPENGRIND_NOTARY_PROFILE:-}" ] || fail "OPENGRIND_NOTARY_PROFILE is not set: the profile saved with 'xcrun notarytool store-credentials'"
  [ -n "${OPENGRIND_RELEASE_URL:-}" ] || fail "OPENGRIND_RELEASE_URL is not set: where this release's DMG will be downloaded from"
  [[ "$OPENGRIND_RELEASE_URL" =~ ^https://[^/]+(/[^/]+)*$ ]] || fail "OPENGRIND_RELEASE_URL must be https with no trailing slash"
  [[ "$OPENGRIND_SIGN_IDENTITY" == "Developer ID Application:"* ]] || fail "OPENGRIND_SIGN_IDENTITY must be a Developer ID Application identity"
  security find-identity -v -p codesigning | grep -qF "\"$OPENGRIND_SIGN_IDENTITY\"" \
    || fail "the identity '$OPENGRIND_SIGN_IDENTITY' is not in the Keychain (security find-identity -v -p codesigning)"
  [ "$(git describe --exact-match --tags --match "v$VERSION" 2>/dev/null)" = "v$VERSION" ] || fail "HEAD is not at the tag v$VERSION"
  [ -z "$(git status --porcelain)" ] || fail "the checkout has changes: a release is built from its tag, clean"
  # A read of the notary history checks the stored credentials before the long build.
  xcrun notarytool history --keychain-profile "$OPENGRIND_NOTARY_PROFILE" >/dev/null 2>&1 \
    || fail "notarytool can't use the profile '$OPENGRIND_NOTARY_PROFILE': save it with 'xcrun notarytool store-credentials'"
fi

# Sparkle's tools come with its binary package, which SwiftPM downloads only for a build of the app (a resolve doesn't).
[ -x "$SPARKLE_BIN/generate_appcast" ] || swift build -c release --product OpenGrindApp >/dev/null
[ -x "$SPARKLE_BIN/generate_appcast" ] || fail "Sparkle's tools are not in $SPARKLE_BIN"

# The update key: the public half in Info.plist must be the Keychain's, or every Mac would refuse the update.
PLIST_KEY="$(plutil -extract SUPublicEDKey raw scripts/app/Info.plist)"
KEYCHAIN_KEY="$("$SPARKLE_BIN/generate_keys" --account "$ACCOUNT" -p 2>/dev/null || true)"
SIGN_APPCAST=1
if [ -z "$KEYCHAIN_KEY" ]; then
  [ "$DRY" = 1 ] || fail "no update key in the Keychain under the account '$ACCOUNT' (Sparkle's generate_keys -f imports a backup)"
  echo "release: no update key in the Keychain; the dry run builds no appcast" >&2; SIGN_APPCAST=0
elif [ "$KEYCHAIN_KEY" != "$PLIST_KEY" ]; then
  fail "the Keychain's update key ($KEYCHAIN_KEY) is not the one in scripts/app/Info.plist ($PLIST_KEY)"
fi

# --- The app.
if [ "$DRY" = 1 ]; then VERSION="$VERSION" scripts/build-app.sh
else SIGN_ID="$OPENGRIND_SIGN_IDENTITY" PROVISIONING_PROFILE="${OPENGRIND_PROVISIONING_PROFILE:-}" VERSION="$VERSION" scripts/build-app.sh; fi
[ "$(plutil -extract CFBundleShortVersionString raw "$APP/Contents/Info.plist")" = "$VERSION" ] || fail "the app was not stamped $VERSION"
if [ "$DRY" = 0 ]; then
  plutil -extract OpenGrindDevelopmentBuild raw "$APP/Contents/Info.plist" >/dev/null 2>&1 && fail "the app is marked as a development build"
  [ "$(plutil -extract CFBundleVersion raw "$APP/Contents/Info.plist")" = "$VERSION" ] || fail "the app's CFBundleVersion is not $VERSION"
fi
# Read into a variable first: grep -q closing the pipe early would fail the line under pipefail.
SIGNED="$(codesign -d --verbose=2 --entitlements - --xml "$APP" 2>&1)"
grep -q com.apple.security.device.audio-input <<<"$SIGNED" || fail "the app lost its microphone entitlement"
grep -q "flags=.*runtime" <<<"$SIGNED" || fail "the app is not signed with the hardened runtime"
if [ "$DRY" = 0 ] && [ -n "${OPENGRIND_PROVISIONING_PROFILE:-}" ]; then
  grep -q "applinks:opengrind.dev" <<<"$SIGNED" || fail "the app has no Associated Domains entitlement though a profile was given"
fi
if [ "$DRY" = 0 ]; then
  grep -q disable-library-validation <<<"$SIGNED" && fail "the release turns library validation off, which only ad-hoc builds may"
  grep -q "TeamIdentifier=not set" <<<"$SIGNED" && fail "the app's signature has no team"
fi

notarize() {  # notarize FILE: submits, waits, and staples the ticket to what was submitted (the app, for a zip of it).
  local file="$1" target="${2:-$1}"
  xcrun notarytool submit "$file" --keychain-profile "$OPENGRIND_NOTARY_PROFILE" --wait --timeout 2h | tee "$OUT/notary.log" || true  # the status line decides, so a refusal still prints Apple's log
  grep -q "status: Accepted" "$OUT/notary.log" || {
    id=$(sed -n 's/^ *id: //p' "$OUT/notary.log" | head -1)
    [ -n "$id" ] && xcrun notarytool log "$id" --keychain-profile "$OPENGRIND_NOTARY_PROFILE" >&2
    fail "notarization of $file was not accepted"; }
  xcrun stapler staple "$target"
  xcrun stapler validate "$target"
}

[ "$DRY" = 0 ] || rm -rf "$OUT"
mkdir -p "$OUT"
if [ "$DRY" = 0 ]; then
  ditto -c -k --keepParent "$APP" "$OUT/OpenGrind-notarize.zip"
  notarize "$OUT/OpenGrind-notarize.zip" "$APP"
  rm -f "$OUT/OpenGrind-notarize.zip"
  spctl --assess --type execute -vv "$APP"
fi

# --- The DMG: the app and a link to Applications in a laid-out window, with the disk's icon (make-dmg.sh).
scripts/make-dmg.sh "$APP" "$DMG"
if [ "$DRY" = 1 ]; then codesign --force --sign - "$DMG"
else codesign --force --timestamp --sign "$OPENGRIND_SIGN_IDENTITY" "$DMG"; fi
hdiutil verify -quiet "$DMG"
if [ "$DRY" = 0 ]; then
  notarize "$DMG"
  spctl --assess --type open --context context:primary-signature -vv "$DMG"
fi

# What is inside the DMG is checked as a person would get it: mounted, the app's signature whole.
MOUNT="$(mktemp -d)"
hdiutil attach -quiet -nobrowse -readonly -mountpoint "$MOUNT" "$DMG"
codesign --verify --deep --strict "$MOUNT/OpenGrind.app" || { hdiutil detach -quiet "$MOUNT"; fail "the app in the DMG doesn't verify"; }
[ "$DRY" = 1 ] || xcrun stapler validate "$MOUNT/OpenGrind.app" || { hdiutil detach -quiet "$MOUNT"; fail "the app in the DMG has no ticket"; }
hdiutil detach -quiet "$MOUNT" && rmdir "$MOUNT"

# --- The appcast. generate_appcast reads the DMG, signs it with the update key, and keeps the items already in appcast.xml.
if [ "$SIGN_APPCAST" = 1 ]; then
  PREFIX="${OPENGRIND_RELEASE_URL:-https://example.invalid/dry-run}/"
  # The Release workflow hands the key in OPENGRIND_SPARKLE_KEY_B64: on its Mac, any tool but generate_keys reading the
  # key from the Keychain waits for a click on an access prompt nobody can see, and the job hangs until it times out.
  sparkle() {  # sparkle TOOL ARGS…: runs one of Sparkle's tools with the update key
    if [ -n "${OPENGRIND_SPARKLE_KEY_B64:-}" ]; then
      printf '%s' "$OPENGRIND_SPARKLE_KEY_B64" | base64 --decode | "$SPARKLE_BIN/$1" --ed-key-file - "${@:2}"
    else
      "$SPARKLE_BIN/$1" --account "$ACCOUNT" "${@:2}"
    fi
  }
  ARGS=(--download-url-prefix "$PREFIX" --maximum-versions 3)
  [ "$ROLLOUT" = 0 ] || ARGS+=(--phased-rollout-interval "$ROLLOUT")
  sparkle generate_appcast "${ARGS[@]}" "$OUT"
  # generate_appcast points every item's DMG at this release's folder, which would re-upload every older DMG with each
  # release. Each older DMG already sits in its own release, so its item goes back to that one. Only this release's DMG,
  # its deltas and the appcast go up with it.
  if [[ "$PREFIX" == */v$VERSION/ ]]; then
    BASE="${PREFIX%v$VERSION/}"
    perl -pi -e 's{\Q'"$PREFIX"'\EOpenGrind-([0-9][0-9.]*)\.dmg}{$1 eq "'"$VERSION"'" ? $& : "'"$BASE"'v$1/OpenGrind-$1.dmg"}ge' "$OUT/appcast.xml"
  fi
  grep -Eq "sparkle:shortVersionString(>|=\")$VERSION" "$OUT/appcast.xml" || fail "the appcast has no item for $VERSION"
  grep -q 'sparkle:edSignature=' "$OUT/appcast.xml" || fail "the appcast's item is not signed"
  sparkle sign_update --verify "$DMG" \
    "$(sed -n 's/.*sparkle:edSignature="\([^"]*\)".*/\1/p' "$OUT/appcast.xml" | head -1)" || fail "the DMG's update signature doesn't verify"
  echo "appcast: $OUT/appcast.xml"
fi

echo "DMG: $DMG ($(du -h "$DMG" | cut -f1))"
if [ "$DRY" = 1 ]; then
  echo "Dry run: ad-hoc signed, not notarized. Nothing to publish."
else
  # Every file the appcast names in this release's folder (this DMG and the delta updates from older versions) goes up with
  # it, or an older Mac's update 404s. Older DMGs stay in their own releases.
  FILES=("$OUT/appcast.xml")
  while read -r name; do FILES+=("$OUT/$name"); done < <(grep -o "url=\"${PREFIX//./\\.}[^\"]*\"" "$OUT/appcast.xml" | sed "s|^url=\"$PREFIX||; s|\"$||" | sort -u)
  for f in "${FILES[@]}"; do [ -f "$f" ] || fail "the appcast names $(basename "$f"), which isn't in $OUT"; done
  cat <<EOF
Ready to publish v$VERSION. Nothing has been uploaded. Then:
  gh release create v$VERSION $(printf '"%s" ' "${FILES[@]}")--title "OpenGrind $VERSION"
  and right after, tell the apps: the maintainers' after-release step runs the Publisher now, or the hourly one does within the hour
EOF
fi
