#!/bin/bash
# One command for the whole proof. Usage: run.sh <catalog.db>
# Makes user.db and a 10,000-row copy next to a scratch folder, builds, runs both lists at both sizes, prints a table.
# A window opens and scrolls by itself for about a minute. Don't touch the mouse or keyboard while it runs.
set -euo pipefail
cd "$(dirname "$0")"
data=$(mktemp -d)
trap 'rm -rf "$data"' EXIT
./make-data.sh "$1" "$data" > /dev/null
swift build -c release 2>&1 | tail -1
echo "Mac: $(sysctl -n machdep.cpu.brand_string), macOS $(sw_vers -productVersion), $(sysctl -n hw.memsize | awk '{print $1/2^30}') GB"
for db in catalog.db catalog-10k.db; do
  for ui in swiftui appkit; do
    .build/release/explore-proof "$data/$db" "$data/user.db" $ui 2>/dev/null | grep '^RESULT'
  done
done | awk -F'|' '
BEGIN { printf "%-20s %6s | %8s %8s %8s %6s | %7s %7s %7s | %8s | %s\n", "list", "rows", "open ms", "chg med", "chg max", "query", "frame", "worst", "stutter", "mem grow", "target met?" }
{ ok = ($5 < 100 && $7 < 50 && $8 == 0 && $14 == 0 && $16 < 5) ? "yes" : "NO"
  printf "%-20s %6d | %8.0f %8.0f %8.0f %6.1f | %7.1f %7.1f %7d | %6.1f MB | %s\n", $3, $4, $5, $6, $7, $2, $10, $13, $14, $16, ok }'
echo "open: target under 100. change: under 50 (max of 12 changes). stutter: frames over 25 ms during a 4 s top-to-bottom scroll. mem grow: MB gained over the last 5 of 6 scroll round trips."
