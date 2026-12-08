#!/usr/bin/env bash
# Compiles and runs test/webkit-smoke.swift against the committed editor bundle.
# Optional argument: a directory to write light/dark snapshots into.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
bundle="$here/../../../shared/web/editor"
work="$(mktemp -d "${TMPDIR:-/tmp}/opengrind-webkit-smoke.XXXXXX")"
trap 'rm -rf "$work"' EXIT

xcrun swiftc -swift-version 5 -O -o "$work/webkit-smoke" "$here/webkit-smoke.swift"
"$work/webkit-smoke" "$bundle" "$@"
