#!/usr/bin/env bash
# The checks, tests, Publisher and releases, run on this Mac.
#
#   jobs/local/local.sh setup              once, for a new contributor: .venv with the Python packages the checks import, and the pre-push
#                                          hook (git config core.hooksPath jobs/local/hooks), which runs `quick` before every push
#   jobs/local/local.sh quick              the fast checks, in seconds: docs rule, prompt rule, parity of the two apps, the diagrams
#   jobs/local/local.sh diagrams [--check] draw the README's diagrams again (node docs/diagrams/render.mjs); --check fails when a committed
#                                          SVG doesn't match its spec. Skipped, and says so, while docs/diagrams/render.mjs isn't there
#   jobs/local/local.sh sync               write the copies listed in parity.json from their sources in shared/
#   jobs/local/local.sh check [ids…|all]   docs rule, prompt rule, parity of the two apps, the diagrams, kinds, catalog build, API parse, API tests if the API changed, the board
#                                          engine's conformance set and node tests, the drawing-needs bench, and verify of the questions changed against origin/main
#                                          (or the ids, or everything)
#                                          It also runs the test-wait guard and the Codebase room's Swift suites, never the whole Swift suite
#                                          and, when windows/ (or formats/, shared/, the prompts) changed and dotnet is found, dotnet test windows/OpenGrind.slnx.
#                                          With CHECK_BASE=<commit>, "changed" is since that commit, for every kind: a kind's checker runs on its
#                                          changed questions, or in full when it or what it reads changed (jobs/verify/changed.py --kinds)
#                                          CI sets CHECK_NO_APP_SUITES, CHECK_VERIFY_ELSEWHERE and CHECK_NO_FULL_BUILD to hand those parts to its
#                                          own jobs (jobs/local/ci_plan.py decides which run)
#   jobs/local/local.sh readability ids…   the lines that read hardest in each design question's explanation (docs/writing-stories.md,
#                                          "Words"), listed to fix, never scored; exits 1 when it lists any. Not part of check
#   jobs/local/local.sh look <id> <folder> a story's pages and every picture on sheets, as the apps draw them, to look at before a review
#   jobs/local/local.sh todo <kind> [--claims] which questions of a kind (dsa, sql, hld, lld, ml, genai, aiinfra) still need writing, where
#                                          each stands, most-asked lists first; --claims marks the ones someone has claimed in an issue
#   jobs/local/local.sh write <dsa|sql> ids… write coding or SQL questions with agents on your Claude plan, in this checkout: writer,
#                                          readers, fixes and check, resumable; commits nothing (jobs/local/write.py, the kind's guide)
#   jobs/local/local.sh catalog            the whole catalog's build and the drawing-needs bench on its pages, the part of check that takes longest
#   jobs/local/local.sh tests              the whole Swift suite, on demand (a change to shared code, before a release): the built catalog
#                                          and the dev shards prepared first, so no test skips for want of them, and a missing toolchain
#                                          fails the real-tool tests instead of skipping. The dev shards need a signing key the app trusts
#                                          (see below); without one the tests that need them skip, and so may the others
#   jobs/local/local.sh budgets            the Swift speed budgets (`withinBudget`), one test at a time with OPENGRIND_BUDGETS=1. Run it on an
#                                          idle Mac: everywhere else a budget is measured and not judged (docs/mac/testing.md)
#   jobs/local/local.sh board              the Swift tests of the board engine's app side and the prompt snapshots
#   jobs/local/local.sh board-all [DIR]    the board engine's checks on the whole catalog, run once and on demand, never on every check:
#                                          Python and Swift sheets agree, every worked line works, every figure lays out, the drawing-needs
#                                          bench gives the same outcomes with the app's reader. DIR is a folder of
#                                          saved replies to replay as well. A check whose script isn't there yet is skipped and says so.
#   jobs/local/local.sh deploy-server     the write API (server/): its database migrations, its secrets, the Worker.
#                                          Needs the account's token and OPENGRIND_API_ID_SALT / OPENGRIND_API_SESSION_KEY (optionally OPENGRIND_API_ANTHROPIC_KEY and the website's
#                                          OPENGRIND_API_GITHUB_WEB_SECRET / OPENGRIND_API_TURNSTILE_SECRET), from the environment or from
#                                          the file OPENGRIND_ENV_FILE names. Nothing is printed. It is not run by `publish`, and not by itself.
#   jobs/local/local.sh smoke [--rollback] [--resign] the smoke test: a clean client reads what is live; --rollback puts the earlier version back if it is broken.
#                                          Exit 0 good, 1 broken and rolled back, 2 broken and not put right, 3 stale or expired (--resign signs it again), 4 host unreachable, 5 the test crashed, 6 rollback not tried (lease held)
#   jobs/local/local.sh publish [args…]    the Publisher: shards, signed pointer, gates, upload to the files Worker.
#                                          Args are publish.py's: --dry-run, --kind hourly|daily|weekly|manual, --accept counts|tags|missing
#   jobs/local/local.sh windows [push|build|tour|pull|all]  the Windows app on the Windows 11 build VM (windows/tools/vm/win.sh), all four by
#                                          default: copy windows/, shared/ and formats/ in, build OpenGrind.App, run shared/tour.json on it, and
#                                          pull the pictures to ~/.cache/opengrind-tour/windows/. Starts the VM if it is off; never stops it.
#   jobs/local/local.sh release [--dry-run] the Mac release: app and DMG signed with Developer ID, notarized and stapled, and the
#                                          Sparkle appcast, in mac/build/release/; nothing uploaded. --dry-run needs no certificate: ad-hoc signed,
#                                          not notarized, in mac/build/release-dry-run/. Never run by anything else. See mac/scripts/release.sh.
#   jobs/local/local.sh windows-release [--test|--tour|--arm64|--x64]  the Windows release: MSIX packages for x64 and Arm64, the bundle
#                                          and the Store upload, built on the Windows VM and pulled to ~/.cache/opengrind-package/<version>/;
#                                          signed with a test certificate only; nothing uploaded. --test installs and starts the Arm64 package in
#                                          the VM, --tour also runs shared/tour.json from it. See windows/tools/package.sh.
#
# The Publisher reads everything from the environment (see jobs/publish/publish.py): OPENGRIND_CF_ACCOUNT, and the token as
# OPENGRIND_CF_TOKEN or as a named line in the file OPENGRIND_ENV_FILE points at (the job reads it, nothing prints it). This script
# adds nothing; the signing key comes from OPENGRIND_SIGNING_KEY, or from the login Keychain item OPENGRIND_SIGNING_KEYCHAIN names.
# A real publish needs that key. A dry run doesn't: without it the pointer is left unsigned, and without OPENGRIND_EVIDENCE_DIR (and
# OPENGRIND_EVIDENCE_KEY) the run builds on the catalog and community data alone and reports the tag and count checks instead of stopping.
set -euo pipefail
# A relative env file is relative to where this was run, not to the repo this script moves into.
if [ -n "${OPENGRIND_ENV_FILE:-}" ] && [ -f "$OPENGRIND_ENV_FILE" ]; then OPENGRIND_ENV_FILE="$(cd "$(dirname "$OPENGRIND_ENV_FILE")" && pwd)/$(basename "$OPENGRIND_ENV_FILE")"; export OPENGRIND_ENV_FILE; fi
# A relative PYTHON is relative to where this was run, and the scripts that cd into mac/ would lose it: make it absolute.
case "${PYTHON:-}" in /*|"") ;; */*) PYTHON="$PWD/$PYTHON";; esac
cd "$(dirname "$0")/../.."
PY="${PYTHON:-$([ -x .venv/bin/python ] && echo "$PWD/.venv/bin/python" || command -v python3)}"
WRANGLER="npx --yes wrangler@4.156.0"
cores=$(sysctl -n hw.ncpu 2>/dev/null || getconf _NPROCESSORS_ONLN)

# The Windows app on the build VM (docs/two-apps.md): push, build, the shared tour, and its pictures back on this Mac.
windows_app() {
  # OG_LANE=<name> keeps a lane's files, task and pictures apart when several agents use the VM at once (C:\og-<name>).
  local win=windows/tools/vm/win.sh root='C:\og'"${OG_LANE:+-$OG_LANE}"
  local exe="$root"'\windows\OpenGrind.App\bin\ARM64\Debug\net10.0-windows10.0.19041.0\win-arm64\OpenGrind.exe'
  local out="$HOME/.cache/opengrind-tour/windows${OG_LANE:+-$OG_LANE}"
  "$win" status | grep -q "ssh: ok" || "$win" start
  case "$1" in push|all)
    "$win" push windows shared formats mac/Sources/OpenGrindCore/Resources
    # The online assessment stops' questions from the built catalog (mac/scripts/bundle-catalog.sh), so their hidden tests need no network.
    if [ -d mac/build/catalog/q ]; then
      rm -rf mac/build/tour-catalog && mkdir -p mac/build/tour-catalog/q
      for id in $("$PY" -c 'import json; print(" ".join(sorted({i for s in json.load(open("shared/tour.json"))["stops"] if s["open"].startswith("assessment-") for i in s["open"].split(":", 1)[1].split("+")})))'); do
        cp "mac/build/catalog/q/$id.json" mac/build/tour-catalog/q/
      done
      "$win" push mac/build/tour-catalog
    fi ;;
  esac
  case "$1" in build|all) "$win" build windows/OpenGrind.App/OpenGrind.App.csproj -nologo -v q ;; esac
  case "$1" in tour|all)
    "$win" ssh "if exist $root\.vm\tour rmdir /s /q $root\.vm\tour" || true
    # Each tour leaves its data root (a catalog, 100 MB or so) in the VM's temp folder, and a full disk makes the catalog fail to open: "database or disk is full".
    "$win" ssh 'powershell -NoProfile -Command "Get-ChildItem $env:TEMP -Directory -Filter OpenGrind-tour-* | where { $_.LastWriteTime -lt (Get-Date).AddHours(-1) } | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue"' || true
    # The VM's speech models (the voice pack english_2026-10), so the tour shows voice as downloaded, as the Mac's does.
    RUN_UI_TIMEOUT=1200 RUN_UI_ENV="OG_SPEECH_MODELS=C:\\vbmodels-2610 OPENGRIND_TOUR_CATALOG=$root\\mac\\build\\tour-catalog" "$win" run-ui "$exe" "--tour=$root\shared\tour.json --snapshots=$root\.vm\tour" ;;
  esac
  case "$1" in pull|all)
    mkdir -p "$out"
    for name in $("$win" ssh "dir /b $root\.vm\tour" | tr -d '\r'); do "$win" pull "$root\.vm\tour\\$name" "$out/$name"; done
    echo "pictures in $out" ;;
  esac
}

# A NAME=value line of the file OPENGRIND_ENV_FILE names, or the variable NAME. Printed to nothing but the caller's pipe.
value_of() {
  if [ -n "${!1:-}" ]; then printf '%s' "${!1}"; return 0; fi
  if [ -n "${OPENGRIND_ENV_FILE:-}" ] && [ -f "$OPENGRIND_ENV_FILE" ]; then
    sed -n "s/^$1=//p" "$OPENGRIND_ENV_FILE" | tail -1 | sed "s/^['\"]//; s/['\"]$//" | tr -d '\n'
  fi
  return 0
}

deploy_server() {
  local token; token=$(value_of OPENGRIND_CF_TOKEN); [ -n "$token" ] || token=$(value_of CLOUDFLARE_OPENGRIND_API_TOKEN)
  [ -n "$token" ] || { echo "no Cloudflare token: set OPENGRIND_CF_TOKEN or OPENGRIND_ENV_FILE" >&2; exit 1; }
  export CLOUDFLARE_API_TOKEN="$token" WRANGLER_SEND_METRICS=false
  cd server
  $WRANGLER d1 migrations apply opengrind-community --remote
  $WRANGLER deploy
  # The Worker exists now. A secret is set only if it isn't there: a changed ID_SALT would make every returning person a new one.
  # OPENGRIND_ROTATE_SECRETS=1 sets both again.
  local have; have=$($WRANGLER secret list 2>/dev/null || true)
  for pair in ID_SALT:OPENGRIND_API_ID_SALT SESSION_KEY:OPENGRIND_API_SESSION_KEY; do
    if [ "${OPENGRIND_ROTATE_SECRETS:-}" != 1 ] && printf '%s' "$have" | grep -q "\"${pair%%:*}\""; then echo "${pair%%:*} is already set"; continue; fi
    secret=$(value_of "${pair#*:}"); [ -n "$secret" ] || { echo "no value for ${pair#*:}" >&2; exit 1; }
    printf '%s' "$secret" | $WRANGLER secret put "${pair%%:*}" >/dev/null
    echo "${pair%%:*} set"
  done
  # The share page on opengrind.dev needs its GitHub sign-in secret and its human-check secret; without them its routes answer 503.
  for pair in GITHUB_WEB_CLIENT_SECRET:OPENGRIND_API_GITHUB_WEB_SECRET TURNSTILE_SECRET:OPENGRIND_API_TURNSTILE_SECRET; do
    if [ "${OPENGRIND_ROTATE_SECRETS:-}" != 1 ] && printf '%s' "$have" | grep -q "\"${pair%%:*}\""; then echo "${pair%%:*} is already set"; continue; fi
    if [ -z "$(value_of "${pair#*:}")" ]; then echo "${pair%%:*} not set: sharing from the website stays off until it is"; continue; fi
    value_of "${pair#*:}" | $WRANGLER secret put "${pair%%:*}" >/dev/null
    echo "${pair%%:*} set"
  done
  # The model key for /v1/match is optional: without it that route answers 503 and the app falls back to its own search.
  if [ "${OPENGRIND_ROTATE_SECRETS:-}" != 1 ] && printf '%s' "$have" | grep -q '"ANTHROPIC_API_KEY"'; then
    echo "ANTHROPIC_API_KEY is already set"
  elif [ -n "$(value_of OPENGRIND_API_ANTHROPIC_KEY)" ]; then
    value_of OPENGRIND_API_ANTHROPIC_KEY | $WRANGLER secret put ANTHROPIC_API_KEY >/dev/null
    echo "ANTHROPIC_API_KEY set"
  else
    echo "ANTHROPIC_API_KEY not set: matching answers 503 until it is"
  fi
}

publisher() {
  case " $* " in
    *" --dry-run "*|*" --setup "*|*" --help "*|*" -h "*) ;;
    *) [ -n "${OPENGRIND_SIGNING_KEY:-}${OPENGRIND_SIGNING_KEYCHAIN:-}" ] || {
         echo "publish needs OPENGRIND_SIGNING_KEY, or OPENGRIND_SIGNING_KEYCHAIN naming the login Keychain item that holds it (a --dry-run needs neither)" >&2; exit 2; } ;;
  esac
  "$PY" jobs/publish/publish.py "$@"
}

# The Swift suites of the board engine's app side, and the prompt snapshots it must leave alone.
BOARD_SUITES="BoardConfigTests|CueReaderTests|CueConformanceTests|CueTimingTests|SessionSheetTests|CuesPromptTests|PromptSnapshotTests|BoardSettingsFileTests|BoardDataReaderTests|CueRoomTests|RunOnBoardTests|RunHostTests|CueLogTests|PromptPartsTests"

board() {
  (cd mac && swift test --filter "$BOARD_SUITES")
}

# Every Swift test. The git-ignored inputs some tests read are made first (the built catalog, the dev shards and their hidden tests),
# and OPENGRIND_NO_SKIPS=1 makes anything still missing (a toolchain, a built file) fail the tests that need it instead of skipping them.
# The Codebase questions are built into a folder of their own for the pilot suite.
swift_tests() {
  # One full build of the catalog (minutes): bundle-catalog.sh makes mac/build/catalog, and the SQL tests and the Publisher's dry run
  # read that same build instead of making their own.
  PYTHON="$PY" mac/scripts/bundle-catalog.sh
  export OPENGRIND_SQL_DIST="${OPENGRIND_SQL_DIST:-$PWD/mac/build/catalog}"
  # The dev shards are the Publisher's dry run. With no signing key it makes no bundle, and every test that reads what it leaves needs the
  # bundle too, so those tests skip and the dry run (over 40 minutes on CI's Mac) isn't made.
  local no_skips=1
  if [ -n "${OPENGRIND_SIGNING_KEY:-}${OPENGRIND_SIGNING_KEYCHAIN:-}" ]; then
    OPENGRIND_CATALOG_DIR="$PWD/mac/build/catalog" PYTHON="$PY" mac/scripts/bundle-shards.sh
  else
    find mac/Sources/OpenGrindData/Resources/Shards -mindepth 1 ! -name .gitkeep -delete  # an older bundle isn't this checkout's
    no_skips=""
    echo "tests: no signing key, so no bundled shards, and OPENGRIND_NO_SKIPS is off: a test missing its input skips and says why"
  fi
  local tmp; tmp=$(mktemp -d)
  PYTHONHASHSEED=0 "$PY" jobs/build/build.py "$tmp" --ids="$(ls catalog/questions/codebase | xargs | tr ' ' ',')"
  (cd mac && OPENGRIND_NO_SKIPS="$no_skips" OPENGRIND_CODEBASE_DIST="$tmp" swift test) || { rm -rf "$tmp"; exit 1; }
  rm -rf "$tmp"
}

# The suites that hold a speed budget (each call's own suite, read from the source, not the file's name), run one test at a time so
# no budget competes with another.
budgets() {
  local suites; suites=$("$PY" jobs/check-tests/budget_suites.py)
  (cd mac && OPENGRIND_BUDGETS=1 swift test --no-parallel --filter "$suites")
}

# Runs "$@" if its script ($2, after the interpreter) exists; otherwise says it was skipped.
if_there() {
  if [ -e "$2" ]; then "$@"; else echo "skipped: $2 is not there yet"; fi
}

board_all() {
  local replies="${1:-}"
  board_tmp=$(mktemp -d)
  trap 'rm -rf "$board_tmp"' EXIT
  local tmp="$board_tmp"
  PYTHONHASHSEED=0 "$PY" jobs/build/build.py
  (cd mac && swift build --product opengrind)
  local cli; cli="$(cd mac && swift build --product opengrind --show-bin-path)/opengrind"
  # Sheets on the whole catalog: Python's Facts, rendered by Swift, compared with Python's own sheets.
  if "$PY" mac/tools/board-bench/sheet.py facts --help >/dev/null 2>&1 && "$PY" mac/tools/board-bench/sheet.py twin --help >/dev/null 2>&1; then
    "$PY" mac/tools/board-bench/sheet.py facts --all > "$tmp/facts.jsonl"
    "$cli" dev sheet < "$tmp/facts.jsonl" > "$tmp/swift-sheets.jsonl"
    "$PY" mac/tools/board-bench/sheet.py twin --swift "$tmp/swift-sheets.jsonl"
    # The drawer's prompts on the same facts: Swift's against Python's, rendered with the minimal replies' real search.
    "$cli" dev drawer < "$tmp/facts.jsonl" > "$tmp/swift-drawer.jsonl"
    "$PY" mac/tools/board-bench/sheet.py drawer-twin --swift "$tmp/swift-drawer.jsonl" --facts "$tmp/facts.jsonl"
  else
    echo "skipped: sheet.py has no facts and twin commands yet"
  fi
  # Every worked line of every sheet, read by the Swift reader and applied by the engine in node.
  OPENGRIND_CLI="$cli" if_there node mac/board/test/tools/worked-lines.mjs --pages dist/q
  [ -z "$replies" ] || OPENGRIND_CLI="$cli" if_there node mac/board/test/tools/worked-lines.mjs --pages dist/q --replies "$replies"
  # Every no-run example and every converted figure, laid out at page, lesson and interview size.
  if_there node mac/board/test/tools/layout-all.mjs --pages dist/q --examples formats/examples/figures
  # Every stored run put up and stepped to its end in node, with the defect report at every step. In a browser,
  # with pictures and the view's counts, run-walk.mjs does the same for the pages it is given.
  if_there node mac/board/test/tools/run-steps.mjs --pages dist/q
  # The drawing-needs bench with the app's reader and sheet: the same baseline as check's Python run.
  PYTHON="$PY" OPENGRIND_CLI="$cli" node mac/board/test/tools/needs.mjs --pages dist/q --reader swift
}

# The Codebase room's Swift suites, the pilot suite on the Codebase questions built into a folder of their own,
# so it runs here instead of skipping for want of a dist/. The built catalog is made first (its names suite reads it), and
# OPENGRIND_NO_SKIPS=1 fails a test that still lacks something instead of skipping it.
codebase_suites() {
  # Swift is the Mac's (the weekly verify also runs on the Linux jobs machine); the Python checks above cover the questions there.
  # CHECK_NO_APP_SUITES=1: the Swift and .NET suites run in CI's own Mac and Windows jobs, so the Linux check leaves them out.
  [ -z "${CHECK_NO_APP_SUITES:-}" ] || { echo "skipped: the Codebase room's Swift suites run in the Mac job"; return 0; }
  command -v swift >/dev/null || { echo "skipped: the Codebase room's Swift suites need swift, which this machine doesn't have"; return 0; }
  PYTHON="$PY" mac/scripts/bundle-catalog.sh
  local tmp; tmp=$(mktemp -d)
  PYTHONHASHSEED=0 "$PY" jobs/build/build.py "$tmp" --ids="$(ls catalog/questions/codebase | xargs | tr ' ' ',')"
  (cd mac && OPENGRIND_NO_SKIPS=1 OPENGRIND_CODEBASE_DIST="$tmp" swift test --filter "Codebase|TestLimitTests") || { rm -rf "$tmp"; exit 1; }
  rm -rf "$tmp"
}

smoke() {
  "$PY" jobs/publish/smoke.py "$@"
}

# A new contributor's one command: what `check` needs on this Mac, and the pre-push hook. Safe to run again.
setup() {
  [ -x .venv/bin/python ] || python3 -m venv .venv
  .venv/bin/python -m pip install -q --disable-pip-version-check pyyaml jsonschema cryptography anthropic
  # The diagrams' renderer may bring packages of its own.
  [ ! -f docs/diagrams/package-lock.json ] || (cd docs/diagrams && npm ci --silent)
  git config core.hooksPath jobs/local/hooks
  command -v node >/dev/null || echo "setup: no node on PATH; check needs Node 22 or later"
  command -v swift >/dev/null || echo "setup: no swift on PATH; check needs Xcode's command line tools"
  echo "setup: .venv ready, and the pre-push hook runs jobs/local/local.sh quick"
}

# The README's diagrams, drawn from docs/diagrams/specs/. "$@" is render.mjs's (--check).
diagrams() {
  local renderer=docs/diagrams/render.mjs
  if [ ! -f "$renderer" ]; then echo "diagrams: skipped, $renderer is not there yet"; return 0; fi
  if ! command -v node >/dev/null; then
    [ "${1:-}" = --check ] && [ -n "${DIAGRAMS_OPTIONAL:-}" ] && { echo "diagrams: skipped, no node on PATH"; return 0; }
    echo "diagrams: no node on PATH" >&2; return 1
  fi
  node "$renderer" "$@"
}

# since KIND CMD…: CMD on the questions of KIND changed since CHECK_BASE, on all of them when changed.py says "all", and not at all
# when none changed. Without CHECK_BASE, CMD on everything.
since() {
  local kind="$1" got; shift
  [ -n "${CHECK_BASE:-}" ] || { "$@"; return; }
  got=$(sed -n "s/^$kind //p" <<< "$KINDS")
  if [ "$got" = all ]; then "$@"
  elif [ -n "$got" ]; then "$@" $got
  else echo "$kind: nothing changed since ${CHECK_BASE:0:12}"; fi
}

# The checks that take seconds: what the pre-push hook runs.
# The drawing-needs bench: what a lesson needs, drawn from what the teacher is told, against its baseline. Reads the built pages in dist/q.
needs_bench() {
  PYTHON="$PY" node mac/board/test/tools/needs.mjs --pages dist/q
}

# The checks that need the whole catalog built (about 20 minutes on a 4-core machine): the build itself and the bench on its pages.
catalog_checks() {
  PYTHONHASHSEED=0 "$PY" jobs/build/build.py
  needs_bench
}

quick() {
  "$PY" jobs/check-docs/check_docs.py
  "$PY" jobs/check-prompts/check_prompts.py
  "$PY" jobs/check-parity/check_parity.py
  DIAGRAMS_OPTIONAL=1 diagrams --check
}

case "${1:-}" in
  check)
    shift
    [ -n "${CHECK_OFFLINE:-}" ] || git fetch -q origin
    # An explicit question list is the quick, complete page check. Keep its build isolated so the layout gate sees only the
    # pages under review; the unlisted catalog remains the work of `check all`.
    if [ $# -gt 0 ] && [ "${1:-}" != all ]; then
      ids="$*"
      check_tmp=$(mktemp -d)
      trap 'rm -rf "$check_tmp"' EXIT
      PYTHONHASHSEED=0 "$PY" jobs/build/build.py "$check_tmp" --ids="$(printf '%s' "$ids" | tr ' ' ',')"
      "$PY" jobs/verify/system_design.py $ids
      # Only Build questions (those with a build.yaml) go to the Build check; it refuses any other id.
      build_ids=$(for i in $ids; do ! ls catalog/questions/system-design/*/"$i"/build.yaml >/dev/null 2>&1 || echo "$i"; done | xargs)
      [ -z "$build_ids" ] || "$PY" jobs/verify/lld_build.py $build_ids
      [ -z "$build_ids" ] || "$PY" jobs/verify/lld_lesson.py $build_ids
      # Only Codebase questions go to the Codebase check; it refuses any other id.
      codebase_ids=$(for i in $ids; do [ ! -d "catalog/questions/codebase/$i" ] || echo "$i"; done | xargs)
      [ -z "$codebase_ids" ] || "$PY" jobs/verify/codebase.py $codebase_ids
      [ -z "$codebase_ids" ] || codebase_suites
      "$PY" -m unittest discover -s jobs/verify -p 'test_question_figures.py'
      (cd mac/board && node test/tools/layout-all.mjs --pages "$check_tmp/q")
      # Every question: its plain task and technique, and no other question with the same task.
      "$PY" jobs/verify/plain.py --require $ids
      # No text cut short at a # that YAML takes for a comment.
      "$PY" jobs/verify/cut_texts.py $ids
      sql_ids=$(for i in $ids; do [ ! -d "catalog/questions/sql/$i" ] || echo "$i"; done | xargs)
      [ -z "$sql_ids" ] || "$PY" jobs/verify/sql.py $sql_ids
      # Behavioural stories and Fundamentals cards: the reading rooms' check.
      room_ids=$(for i in $ids; do [ ! -d "catalog/questions/behavioural/$i" ] && [ ! -d "catalog/questions/fundamentals/$i" ] || echo "$i"; done | xargs)
      [ -z "$room_ids" ] || "$PY" jobs/verify/rooms.py $room_ids
      dsa_ids=$(for i in $ids; do [ ! -d "catalog/questions/dsa/$i" ] || echo "$i"; done | xargs)
      # What a DSA or SQL question says or shows before a hint gives nothing away, by the apps' own rules.
      [ -z "$dsa_ids$sql_ids" ] || "$PY" jobs/verify/early_leaks.py $dsa_ids $sql_ids
      [ -z "$dsa_ids" ] || "$PY" jobs/verify/verify.py --jobs="$cores" $dsa_ids
      # A DSA or SQL question must not be one already there: settled by running each against the other's tests.
      # Exit 1 is a repeat and 2 is a comparison that could not run; both stop the check.
      for i in $dsa_ids; do "$PY" jobs/verify/repeat.py "$i" --domain=dsa; done
      for i in $sql_ids; do "$PY" jobs/verify/repeat.py "$i" --domain=sql; done
      exit 0
    fi
    [ "${1:-}" != all ] || unset CHECK_BASE   # all is everything
    [ -z "${CHECK_BASE:-}" ] || KINDS=$("$PY" jobs/verify/changed.py --kinds "$CHECK_BASE")
    "$PY" jobs/check-docs/check_docs.py
    "$PY" jobs/check-prompts/check_prompts.py
    "$PY" jobs/check-parity/check_parity.py
    DIAGRAMS_OPTIONAL=1 diagrams --check
    "$PY" jobs/verify/formats.py
    "$PY" jobs/verify/kinds.py
    "$PY" jobs/verify/levels.py
    "$PY" jobs/verify/plain.py --require
    "$PY" jobs/verify/cut_texts.py
    "$PY" jobs/verify/early_leaks.py
    "$PY" jobs/verify/former.py
    # CHECK_NO_FULL_BUILD=1: the whole catalog's build and the bench on its pages run in CI's catalog job (`local.sh catalog`).
    [ -n "${CHECK_NO_FULL_BUILD:-}" ] || PYTHONHASHSEED=0 "$PY" jobs/build/build.py
    since system-design "$PY" jobs/verify/system_design.py
    since build "$PY" jobs/verify/lld_build.py
    since build "$PY" jobs/verify/lld_lesson.py
    since codebase "$PY" jobs/verify/codebase.py
    since apps "$PY" jobs/verify/apps.py
    since codebase codebase_suites
    "$PY" jobs/verify/sql.py
    "$PY" jobs/verify/rooms.py
    node --check server/src/index.js
    "$PY" -m unittest discover -s jobs/publish -p 'test_*.py'
    "$PY" -m unittest discover -s jobs/review -p 'test_*.py'
    "$PY" -m unittest discover -s jobs/verify -p 'test_*.py'
    "$PY" -m unittest discover -s jobs/check-prompts -p 'test_*.py'
    "$PY" -m unittest discover -s jobs/check-parity -p 'test_*.py'
    "$PY" -m unittest discover -s mac/tools/board-bench -p 'test_*.py'
    # A test that waits on the clock or sleeps instead of waiting for the thing fails on a busy Mac (docs/mac/testing.md).
    "$PY" jobs/check-tests/check_waits.py
    "$PY" -m unittest discover -s jobs/check-tests -p 'test_*.py'
    "$PY" jobs/verify/conformance.py check
    # The sheets' conformance files render from the facts they hold, so a new question that moves the draw passes; a rule change fails.
    PYTHONHASHSEED=0 "$PY" mac/tools/board-bench/sheet.py conformance --check
    (cd mac/board && node --test "test/engine/**/*.test.mjs" test/bundle.test.mjs test/view.test.mjs test/tools/run-walk.test.mjs test/tools/needs.test.mjs)
    # The reading page's drawer (jobs/verify/sketch.mjs) is made from mac/board with its packages: it must match what they make.
    if [ -d mac/board/node_modules ]; then
      (cd mac/board && node --test test/page/*.test.mjs && node build.mjs --check)
    else
      echo "skipped: the board's build check and the page drawer's tests need mac/board/build.sh run once"
    fi
    [ -n "${CHECK_NO_FULL_BUILD:-}" ] || needs_bench
    "$PY" -m py_compile jobs/review/posts.py jobs/verify/changed.py jobs/verify/system_design.py jobs/verify/story.py jobs/verify/story_markdown.py jobs/verify/readability.py jobs/verify/sql.py jobs/verify/lld_build.py jobs/verify/lld_lesson.py jobs/verify/codebase.py jobs/verify/apps.py jobs/verify/codebase_chapter.py jobs/verify/rooms.py jobs/verify/sd_chapter.py jobs/verify/sd_figures.py jobs/verify/lld_chapter.py jobs/verify/lld_story.py jobs/verify/runner.py jobs/verify/kinds.py jobs/verify/formats.py jobs/publish/*.py jobs/verify/levels.py jobs/verify/plain.py jobs/verify/cut_texts.py jobs/verify/early_leaks.py jobs/verify/former.py jobs/verify/repeat.py jobs/verify/repeat_selftest.py jobs/verify/figure_format.py jobs/verify/figure_reading.py jobs/verify/figure_convert.py jobs/verify/conformance.py mac/Sources/OpenGrindRunner/Resources/Harness/recorder.py jobs/verify/runs.py jobs/verify/run_reading.py jobs/verify/run_cases.py jobs/verify/live_cases.py
    if [ "${1:-}" = all ]; then ids=""; elif [ $# -gt 0 ]; then ids="$*"; else ids=$("$PY" jobs/verify/changed.py "${CHECK_BASE:-origin/main}" | xargs); fi
    # verify.py runs DSA questions only; system design, Build and Codebase were checked above.
    if [ -n "$ids" ] && [ "$ids" != all ]; then ids=$(for i in $ids; do [ ! -d "catalog/questions/dsa/$i" ] || echo "$i"; done | xargs); fi
    git diff --quiet "${CHECK_BASE:-origin/main}" -- server formats/api.yaml formats/publisher.json || node --test server/test/*.test.mjs
    # The Windows logic when it, or a file it embeds or reads, changed: only plain net10.0 projects, so this Mac runs them.
    win_paths="windows formats shared mac/Sources/OpenGrindCore/Resources/Prompts"
    if [ -n "${CHECK_NO_APP_SUITES:-}" ]; then
      echo "skipped: the Windows tests run in the Windows job"
    elif ! git diff --quiet "${CHECK_BASE:-origin/main}" -- $win_paths || [ -n "$(git ls-files -o --exclude-standard -- $win_paths)" ]; then
      dotnet_bin=$(command -v dotnet || true)
      if [ -x "$HOME/.dotnet/dotnet" ]; then dotnet_bin="$HOME/.dotnet/dotnet"; export DOTNET_ROOT="$HOME/.dotnet"; fi
      if [ -n "$dotnet_bin" ]; then
        # From windows/, whose global.json puts dotnet test on Microsoft.Testing.Platform: from the root the .NET 10 SDK refuses it.
        # No build servers left behind: MSBuild's reused nodes and the compiler server held some 4 GB after a run.
        win_status=0
        (cd windows && MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 "$dotnet_bin" test --solution OpenGrind.slnx) || win_status=$?
        "$dotnet_bin" build-server shutdown >/dev/null 2>&1 || true
        rm -rf windows/TestResults
        [ "$win_status" -eq 0 ] || exit "$win_status"
      else
        echo "windows/ changed, but no dotnet in ~/.dotnet or on PATH: the Windows tests did not run"
      fi
    fi
    # CHECK_VERIFY_ELSEWHERE=1: CI verifies the DSA questions in its own sharded jobs; here only the lists are checked.
    if [ -n "${CHECK_VERIFY_ELSEWHERE:-}" ]; then "$PY" jobs/verify/verify.py --lists-only
    elif [ "$ids" = all ] || [ "${1:-}" = all ]; then "$PY" jobs/verify/verify.py --jobs="$cores"
    elif [ -z "$ids" ]; then "$PY" jobs/verify/verify.py --lists-only
    else "$PY" jobs/verify/verify.py --jobs="$cores" $ids; fi ;;
  setup) setup ;;
  quick) quick ;;
  catalog) catalog_checks ;;
  diagrams) shift; diagrams "$@" ;;
  sync) "$PY" jobs/check-parity/check_parity.py --sync ;;
  board) board ;;
  tests) swift_tests ;;
  budgets) budgets ;;
  board-all) shift; board_all "$@" ;;
  deploy-server) deploy_server ;;
  publish) shift; publisher "$@" ;;
  smoke) shift; smoke "$@" ;;
  release) shift; mac/scripts/release.sh "$@" ;;
  windows) shift; windows_app "${1:-all}" ;;
  windows-release) shift; windows/tools/package.sh "$@" ;;
  readability) shift; "$PY" jobs/verify/readability.py "$@" ;;
  look) shift; "$PY" jobs/build/look.py "$@" ;;
  todo) shift; "$PY" jobs/local/todo.py "$@" ;;
  write) shift; "$PY" jobs/local/write.py "$@" ;;
  *) sed -n 2,50p "$0"; exit 2 ;;
esac
