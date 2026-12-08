#!/bin/bash
# Puts the live signed pointer and every shard it names into the Windows app (OpenGrind.App/Resources/Shards), as
# mac/scripts/bundle-shards.sh --live does for the Mac, so the first launch opens every page with no network.
# The build copies the folder next to the app; nothing in it is committed. Hidden tests are not copied.
#
#   windows/tools/bundle-shards.sh     the files host's live pointer and shards. This is the only mode: a dry-run bundle needs the
#                                      Mac's publisher and a signing key. To use one, copy the Mac's
#                                      mac/Sources/OpenGrindData/Resources/Shards into the folder above.
set -euo pipefail
cd "$(dirname "$0")/../.."
OUT="windows/OpenGrind.App/Resources/Shards"
mkdir -p "$OUT"
find "$OUT" -mindepth 1 ! -name .gitkeep -delete
HOST="$(python3 -c 'import json;print(json.load(open("formats/server.json"))["host"])')"
SCHEMA="$(sed -n 's/^PRAGMA user_version = \([0-9]*\);/\1/p' formats/catalog.sql)"
curl -fsS "https://$HOST/v$SCHEMA/latest.json" -o "$OUT/latest.json"
python3 - "$OUT/latest.json" <<'PY' | while read -r hash; do curl -fsS "https://$HOST/s/$hash" -o "$OUT/$hash"; done
import json, sys
payload = json.loads(json.load(open(sys.argv[1]))["payload"])
for entry in payload["shards"].values():
    print(entry["h"])
PY
SEQ="$(python3 -c 'import json,sys;print(json.loads(json.load(open(sys.argv[1]))["payload"])["seq"])' "$OUT/latest.json")"
echo "bundled $(ls "$OUT" | grep -vc latest.json) shards, seq $SEQ, $(du -sk "$OUT" | cut -f1) KB -> $OUT"
