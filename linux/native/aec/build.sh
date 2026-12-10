#!/usr/bin/env bash
set -euo pipefail

DIR="$(cd "$(dirname "$0")" && pwd)"
OUT_DIR="${1:-$DIR/build}"
mkdir -p "$OUT_DIR"

CXX="${CXX:-$(command -v clang++ || command -v g++)}"
if [ -z "$CXX" ]; then
  echo "error: no C++ compiler (clang++ or g++) found" >&2
  exit 1
fi

CFLAGS="$(pkg-config --cflags webrtc-audio-processing)"
LIBS="$(pkg-config --libs webrtc-audio-processing)"

# shellcheck disable=SC2086
"$CXX" -std=c++17 -O2 -shared -fPIC -fvisibility=hidden \
  "$DIR/opengrind_aec.cpp" \
  $CFLAGS $LIBS \
  -o "$OUT_DIR/libopengrind_aec.so"

echo "built $OUT_DIR/libopengrind_aec.so"
