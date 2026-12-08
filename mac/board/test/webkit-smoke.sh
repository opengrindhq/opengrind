#!/usr/bin/env bash
# Compiles and runs test/webkit-smoke.swift against the committed board bundle, or against the
# scratch build OPENGRIND_BOARD_DIR names (node build.mjs --out DIR).
# Optional argument: a directory to write pictures (light, dark, the exported PNGs) into.
# OPENGRIND_SMOKE=engine runs only the board engine's checks (the header of webkit-smoke.swift).
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
bundle="${OPENGRIND_BOARD_DIR:-$here/../../../shared/web/board}"
work="$(mktemp -d "${TMPDIR:-/tmp}/opengrind-board-smoke.XXXXXX")"
trap 'rm -rf "$work"' EXIT

xcrun swiftc -swift-version 5 -O -o "$work/webkit-smoke" "$here/webkit-smoke.swift"
"$work/webkit-smoke" "$bundle" "$here/fixtures/array-and-tree.excalidraw" "$@"
