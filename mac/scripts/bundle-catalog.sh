#!/bin/bash
# Builds the catalog (jobs/build) into build/catalog, the files as the server serves them, and
# copies its small files into the app's resources: manifest, index, topics, companies and lists.
# No question ships with the app; each downloads when it is first opened (CatalogStore). Tests read whole questions from build/catalog.
# Run before `swift build`; build-app.sh does.
set -euo pipefail
cd "$(dirname "$0")/.."
FULL="build/catalog"
OUT="Sources/OpenGrindDossier/Resources/Catalog"
PY="${PYTHON:-$( [ -x ../.venv/bin/python ] && echo ../.venv/bin/python || echo python3 )}"
# OPENGRIND_CATALOG_READY=1 keeps a build already in build/catalog (CI restores one from its cache when nothing it is made from changed).
if [ -z "${OPENGRIND_CATALOG_READY:-}" ] || [ ! -f "$FULL/manifest.json" ]; then
  rm -rf "$FULL"
  "$PY" ../jobs/build/build.py "$FULL"
fi
find "$OUT" -mindepth 1 ! -name .gitkeep -delete
cp "$FULL"/*.json "$OUT"/
echo "bundled $(ls "$OUT"/*.json | wc -l | tr -d ' ') files, $(du -sk "$OUT" | cut -f1) KB, no questions -> $OUT"
