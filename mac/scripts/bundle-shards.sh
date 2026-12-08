#!/bin/bash
# Puts a signed pointer and every shard it names into the app's resources, so the first launch opens every page with no network.
# Hidden tests are not copied: they download when a question is first practised.
#
#   scripts/bundle-shards.sh --live     copies what the files host serves now. This is what a release carries: the app's seq floor is
#                                       the bundled pointer's seq, so the bundle must be a pointer that is already live (a bundle
#                                       ahead of the live seq would make the app refuse the live pointer until the next publish).
#   scripts/bundle-shards.sh            builds the shards from this checkout (the Publisher as a dry run: nothing is uploaded, no
#                                       lease is taken) and signs the pointer with OPENGRIND_SIGNING_KEY, or the login Keychain item
#                                       OPENGRIND_SIGNING_KEYCHAIN names. For development and tests only; its seq is one past the live
#                                       one. The dry run also leaves the hidden tests in build/publish-work/out/t, which the app tests use.
#                                       With no signing key it still builds and leaves the hidden tests, but bundles nothing: the app
#                                       trusts only the keys in formats/server.json, so the tests that need the bundle skip and say so.
#
# Without a signed pointer the app ignores the bundle: it opens empty and fills on its first sync. A cold dry run takes minutes
# (compressing the tests); the work folder keeps what it compressed. build-app.sh runs this with --live.
set -euo pipefail
cd "$(dirname "$0")/.."
OUT="Sources/OpenGrindData/Resources/Shards"
PY="${PYTHON:-$( [ -x ../.venv/bin/python ] && echo ../.venv/bin/python || echo python3 )}"
mkdir -p "$OUT"
if [ "${1:-}" = "--live" ]; then
  find "$OUT" -mindepth 1 ! -name .gitkeep -delete
  HOST="$("$PY" -c 'import json;print(json.load(open("../formats/server.json"))["host"])')"
  SCHEMA="$(sed -n 's/^PRAGMA user_version = \([0-9]*\);/\1/p' ../formats/catalog.sql)"
  curl -fsS "https://$HOST/v$SCHEMA/latest.json" -o "$OUT/latest.json"
  "$PY" - "$OUT/latest.json" <<'PY' | while read -r hash; do curl -fsS "https://$HOST/s/$hash" -o "$OUT/$hash"; done
import json, sys
payload = json.loads(json.load(open(sys.argv[1]))["payload"])
for entry in payload["shards"].values():
    print(entry["h"])
PY
else
  WORK="${OPENGRIND_WORK:-build/publish-work}"
  export OPENGRIND_WORK="$PWD/$WORK"
  # The Publisher writes the pointer and every shard, changed or not, into a folder made beside the target and moved in only when
  # it is complete; a failed run leaves the bundle as it was.
  TMP="$PWD/build/shards-bundle"
  rm -rf "$TMP"
  if [ -z "${OPENGRIND_SIGNING_KEY:-}${OPENGRIND_SIGNING_KEYCHAIN:-}" ]; then
    "$PY" ../jobs/publish/publish.py --dry-run --kind manual
    find "$OUT" -mindepth 1 ! -name .gitkeep -delete
    echo "no bundle: no signing key (OPENGRIND_SIGNING_KEY or OPENGRIND_SIGNING_KEYCHAIN), so the tests that need the bundled shards skip; the hidden tests are in $OPENGRIND_WORK/out/t"
    exit 0
  fi
  "$PY" ../jobs/publish/publish.py --dry-run --kind manual --bundle "$TMP"
  find "$OUT" -mindepth 1 ! -name .gitkeep -delete
  cp "$TMP"/* "$OUT"/
fi
SEQ="$("$PY" -c 'import json,sys;print(json.loads(json.load(open(sys.argv[1]))["payload"])["seq"])' "$OUT/latest.json")"
echo "bundled $(ls "$OUT" | grep -vc latest.json) shards, seq $SEQ, $(du -sk "$OUT" | cut -f1) KB -> $OUT"
