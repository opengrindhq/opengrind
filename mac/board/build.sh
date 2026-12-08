#!/usr/bin/env bash
# Installs the pinned dependencies and builds the whiteboard bundle into
# shared/web/board (then jobs/local/local.sh sync copies it into the Mac app). Extra arguments go to build.mjs (--dev, --check).
# See docs/mac/modules/board.md.
set -euo pipefail
cd "$(dirname "$0")"

# `npm ci` installs exactly what package-lock.json records. --ignore-scripts: no package
# needs an install script; esbuild finds its native binary through its optional
# platform package (@esbuild/darwin-arm64) without one.
npm ci --ignore-scripts --no-fund --no-audit --loglevel=error
node build.mjs "$@"
