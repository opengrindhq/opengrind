#!/usr/bin/env bash
# Runs the Linux app's headless screenshot and navigation tours under xvfb-run.
#
#   linux/tools/tour.sh --shell [--snapshots=<dir>] [--data-root=<dir>] [--no-build]
#       Runs ShellTour (Home, Explore, notices, recovery) and ShellTour --tour-others
#       (Lists, Companies, Feed, Settings, Question, Story, Card, NavigationCheck),
#       checks navigation-check.txt for zero FAIL lines and caption-check.txt for zero overlaps.
#
#   linux/tools/tour.sh --shared [tour.json] [--snapshots=<dir>] [--data-root=<dir>] [--no-build]
#       Runs SharedTour against shared/tour.json (or a custom tour file) and checks caption-check.txt.
set -euo pipefail

REPO_ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
MODE=""
TOUR_FILE="$REPO_ROOT/shared/tour.json"
SNAPSHOTS=""
DATA_ROOT=""
BUILD=1
LIVE_CEF=0

while [ $# -gt 0 ]; do
  case "$1" in
    --shell) MODE="shell" ;;
    --others) MODE="others" ;;
    --shared)
      MODE="shared"
      if [ $# -gt 1 ] && [[ "$2" != --* ]]; then
        TOUR_FILE="$2"
        shift
      fi
      ;;
    --snapshots=*) SNAPSHOTS="${1#*=}" ;;
    --snapshots) SNAPSHOTS="$2"; shift ;;
    --data-root=*) DATA_ROOT="${1#*=}" ;;
    --data-root) DATA_ROOT="$2"; shift ;;
    --no-build) BUILD=0 ;;
    --live-cef) LIVE_CEF=1 ;;
    -h|--help)
      sed -n '2,12p' "$0"
      exit 0
      ;;
    *)
      echo "tour.sh: unknown option: $1" >&2
      exit 2
      ;;
  esac
  shift
done

if [ -z "$MODE" ]; then
  echo "tour.sh: specify --shell, --others, or --shared [tour.json]" >&2
  exit 2
fi

if ! command -v xvfb-run >/dev/null 2>&1; then
  echo "tour.sh: xvfb-run is required for headless tours (sudo apt-get install xvfb)." >&2
  exit 1
fi

TEMP_ROOT=""
cleanup() {
  if [ -n "$TEMP_ROOT" ] && [ -d "$TEMP_ROOT" ]; then
    rm -rf "$TEMP_ROOT"
  fi
}
trap cleanup EXIT

if [ -z "$SNAPSHOTS" ]; then
  SNAPSHOTS="$REPO_ROOT/linux/build/tour-$MODE"
fi
mkdir -p "$SNAPSHOTS"

if [ -z "$DATA_ROOT" ]; then
  TEMP_ROOT="$(mktemp -d "${TMPDIR:-/tmp}/opengrind-linux-tour-XXXXXX")"
  DATA_ROOT="$TEMP_ROOT"
fi
mkdir -p "$DATA_ROOT"

# Seed a self-contained offline catalog.db when no bundled shards or prebuilt catalog exist.
if [ ! -f "$DATA_ROOT/catalog.db" ] && [ ! -f "$REPO_ROOT/windows/OpenGrind.App/Resources/Shards/latest.json" ]; then
  python3 - "$REPO_ROOT/formats/catalog.sql" "$DATA_ROOT/catalog.db" <<'PY'
import json, sqlite3, sys

schema_path, db_path = sys.argv[1], sys.argv[2]
conn = sqlite3.connect(db_path)
with open(schema_path, "r", encoding="utf-8") as fh:
    conn.executescript(fh.read())

def page_blob(obj):
    return json.dumps(obj, separators=(",", ":")).encode("utf-8")

cur = conn.cursor()
cur.executescript("""
INSERT INTO category VALUES ('dsa', 'DSA', 'code', 1, 7);
INSERT INTO category VALUES ('system-design', 'System Design', 'design', 2, 3);
INSERT INTO category VALUES ('build', 'Build', 'code', 3, 2);
INSERT INTO category VALUES ('sql', 'SQL', 'query', 4, 2);
INSERT INTO category VALUES ('behavioural', 'Behavioural', 'story', 5, 2);
INSERT INTO category VALUES ('fundamentals', 'Fundamentals', 'card', 6, 4);
INSERT INTO category VALUES ('debug-review', 'Codebase', 'fix', 7, 2);

INSERT INTO track VALUES ('arrays', 'dsa', 'Arrays & Hashing', 1, 5);
INSERT INTO track VALUES ('graphs', 'dsa', 'Graphs', 2, 2);
INSERT INTO track VALUES ('hld-core', 'system-design', 'Core HLD', 1, 2);
INSERT INTO track VALUES ('hld-genai', 'system-design', 'Gen AI', 2, 1);
INSERT INTO track VALUES ('lld', 'build', 'Low-level design', 1, 2);
INSERT INTO track VALUES ('sql-joins', 'sql', 'Joins & Grouping', 1, 2);
INSERT INTO track VALUES ('leadership', 'behavioural', 'Leadership', 1, 2);
INSERT INTO track VALUES ('os', 'fundamentals', 'Operating Systems', 1, 3);
INSERT INTO track VALUES ('net', 'fundamentals', 'Networks', 2, 1);
INSERT INTO track VALUES ('codebase-fix', 'debug-review', 'Bug fixes', 1, 2);

INSERT INTO topic VALUES ('arrays/hash', 'arrays', 'Hash Maps');
INSERT INTO topic VALUES ('graphs/bfs', 'graphs', 'BFS & Shortest Path');
INSERT INTO topic VALUES ('hld-core/cache', 'hld-core', 'Caching');
INSERT INTO topic VALUES ('hld-genai/rag', 'hld-genai', 'RAG');
INSERT INTO topic VALUES ('lld/cache', 'lld', 'Cache Design');
INSERT INTO topic VALUES ('sql-joins/basic', 'sql-joins', 'Joins');
INSERT INTO topic VALUES ('leadership/conflict', 'leadership', 'Conflict');
INSERT INTO topic VALUES ('os/memory', 'os', 'Virtual Memory');
INSERT INTO topic VALUES ('net/tcp', 'net', 'TCP');
INSERT INTO topic VALUES ('codebase-fix/perf', 'codebase-fix', 'Performance');

INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes) VALUES
  (1, 'two-sum', 'dsa', 'arrays', 'arrays/hash', 'Two Sum', 'Find two indices whose values sum to target.', '', 1, 'code', 'verified', 7),
  (2, 'lru-cache', 'dsa', 'arrays', 'arrays/hash', 'LRU Cache', 'Design an O(1) least recently used cache.', '', 2, 'code', 'verified', 7),
  (3, 'trapping-rain-water', 'dsa', 'arrays', 'arrays/hash', 'Trapping Rain Water', 'Compute trapped water after rain.', '', 3, 'code', 'verified', 7),
  (4, 'longest-substring-without-repeating', 'dsa', 'arrays', 'arrays/hash', 'Longest Substring Without Repeating Characters', 'Sliding window longest unique substring.', '', 2, 'code', 'verified', 7),
  (5, 'word-ladder', 'dsa', 'graphs', 'graphs/bfs', 'Word Ladder', 'Shortest transformation sequence.', '', 3, 'code', 'verified', 7),
  (6, 'number-of-islands', 'dsa', 'graphs', 'graphs/bfs', 'Number of Islands', 'Count connected islands in a grid.', '', 2, 'code', 'verified', 7),
  (22, 'merge-intervals', 'dsa', 'arrays', 'arrays/hash', 'Merge Intervals', 'Merge all overlapping intervals into non-overlapping ranges.', '', 2, 'code', 'verified', 7),
  (7, 'hld-url-shortener', 'system-design', 'hld-core', 'hld-core/cache', 'Design a URL Shortener', 'Shorten and redirect URLs at scale.', '', 2, 'design', 'verified', 7),
  (8, 'design-recommendation-feed', 'system-design', 'hld-core', 'hld-core/cache', 'Design a Recommendation Feed', 'Rank and fan out personalized items.', '', 2, 'design', 'verified', 7),
  (9, 'design-rag-pipeline', 'system-design', 'hld-genai', 'hld-genai/rag', 'Design a RAG Pipeline', 'Retrieval-augmented generation architecture.', '', 3, 'design', 'verified', 1),
  (10, 'build-in-memory-cache', 'build', 'lld', 'lld/cache', 'Build an In-Memory Cache', 'Implement a TTL cache with eviction.', '', 2, 'build', 'verified', 1),
  (11, 'build-parking-lot', 'build', 'lld', 'lld/cache', 'Design a Parking Lot', 'Object-oriented parking lot manager.', '', 2, 'design', 'verified', 1),
  (12, 'sql-second-highest', 'sql', 'sql-joins', 'sql-joins/basic', 'Second Highest Salary', 'Query the second highest distinct salary.', '', 1, 'query', 'verified', 7),
  (13, 'sql-top-earners', 'sql', 'sql-joins', 'sql-joins/basic', 'Department Top Earners', 'Window function ranking by department.', '', 3, 'query', 'verified', 7),
  (14, 'tell-me-conflict', 'behavioural', 'leadership', 'leadership/conflict', 'Disagreement With a Teammate', 'Resolve a technical disagreement constructively.', '', 2, 'story', 'verified', 1),
  (15, 'tell-me-failure', 'behavioural', 'leadership', 'leadership/conflict', 'A Project That Missed the Mark', 'Own a mistake and adapt.', '', 2, 'story', 'verified', 1),
  (16, 'card-page-fault', 'fundamentals', 'os', 'os/memory', 'What happens on a page fault?', 'Trace virtual memory fault handling in the OS.', '', 2, 'card', 'verified', 1),
  (17, 'card-deadlock', 'fundamentals', 'os', 'os/memory', 'Four Coffman conditions for deadlock', 'Mutual exclusion, hold and wait, no preemption, circular wait.', '', 1, 'card', 'verified', 1),
  (18, 'card-context-switch', 'fundamentals', 'os', 'os/memory', 'Process vs thread context switch', 'Compare kernel and TLB costs across process and thread switches.', '', 2, 'card', 'verified', 1),
  (19, 'card-access-token-versus-refresh-token', 'fundamentals', 'net', 'net/tcp', 'Access token versus refresh token', 'Compare short-lived bearer access tokens with long-lived refresh tokens.', '', 1, 'card', 'verified', 1),
  (20, 'codebase-fix-leak', 'debug-review', 'codebase-fix', 'codebase-fix/perf', 'Fix Memory Leak in Worker Pool', 'Trace and fix a worker pool leak.', '', 2, 'fix', 'verified', 9),
  (21, 'codebase-slow-query', 'debug-review', 'codebase-fix', 'codebase-fix/perf', 'Speed Up Slow Report Query', 'Index and batch report queries.', '', 3, 'fix', 'verified', 1);

INSERT INTO company (cid, id, name, aliases) VALUES
  (1, 'amazon', 'Amazon', 'AWS'),
  (2, 'google', 'Google', 'Alphabet'),
  (3, 'meta', 'Meta', 'Facebook'),
  (4, 'stripe', 'Stripe', '');

INSERT INTO role_family (id, name, sort) VALUES
  ('swe', 'Software engineer', 1);

INSERT INTO level_band (id, name, sort) VALUES
  ('entry', 'Entry', 1),
  ('mid', 'Mid', 2),
  ('senior', 'Senior', 3),
  ('staff', 'Staff', 4);

INSERT INTO ladder (cid, family, band, label, aliases) VALUES
  (2, 'swe', 'entry', 'L3', ''),
  (2, 'swe', 'mid', 'L4', ''),
  (2, 'swe', 'senior', 'L5', ''),
  (2, 'swe', 'staff', 'L6', '');

INSERT INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on, score) VALUES
  (1, 1, 55, 28, 48, '2026-10', 98.0),
  (1, 2, 42, 20, 36, '2026-09', 90.0),
  (1, 7, 34, 18, 30, '2026-10', 86.0),
  (2, 1, 30, 14, 24, '2026-10', 78.0),
  (2, 5, 25, 11, 21, '2026-09', 74.0),
  (3, 3, 28, 13, 22, '2026-10', 76.0),
  (4, 2, 19, 9, 15, '2026-08', 65.0);

INSERT INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, companies, tagged, last_on, score, months, top_companies)
SELECT rid, sum(n_all), sum(n_6mo), sum(n_6mo), sum(n_12mo), count(*), 0, max(last_on), sum(score),
       '2026-08:4,2026-09:6,2026-10:9', 'Amazon, Google'
FROM qc GROUP BY rid;

INSERT INTO c_stats (cid, tier, reports, questions, times, last_on)
SELECT cid, 1, sum(n_all), count(*), sum(n_all), max(last_on) FROM qc GROUP BY cid;

INSERT INTO list (lid, id, name, description, kind, cid, family, band, category_id, n, built_on) VALUES
  (1, 'dsa-essential-150', 'DSA Essential 150', 'High-leverage coding problems across core patterns.', 'path', NULL, NULL, NULL, 'dsa', 5, '2026-10-01'),
  (2, 'blind-75', 'Blind 75', 'Classic compact coding practice list.', 'path', NULL, NULL, NULL, 'dsa', 4, '2026-10-01'),
  (3, 'system-design-hld-core', 'System Design Core', 'Foundational distributed architecture questions.', 'path', NULL, NULL, NULL, 'system-design', 2, '2026-10-01'),
  (4, 'build-core', 'Build Core', 'Hands-on component and LLD problems.', 'path', NULL, NULL, NULL, 'build', 2, '2026-10-01'),
  (5, 'sql-essential-50', 'SQL Essential 50', 'Essential SQL joins and window functions.', 'path', NULL, NULL, NULL, 'sql', 2, '2026-10-01'),
  (6, 'behavioural-core', 'Behavioural Core', 'Core leadership and collaboration stories.', 'path', NULL, NULL, NULL, 'behavioural', 2, '2026-10-01'),
  (7, 'cs-core', 'CS Core', 'Operating systems and networking flashcards.', 'path', NULL, NULL, NULL, 'fundamentals', 4, '2026-10-01'),
  (8, 'codebase-core', 'Codebase Core', 'Debugging and code-review exercises.', 'path', NULL, NULL, NULL, 'debug-review', 2, '2026-10-01'),
  (9, 'system-design-genai', 'System Design: Gen AI', 'LLM and retrieval architecture questions.', 'path', NULL, NULL, NULL, 'system-design', 1, '2026-10-01');

INSERT INTO list_group (gid, lid, parent, pos, name) VALUES
  (1, 1, NULL, 1, 'Arrays & Hashing'),
  (2, 1, NULL, 2, 'Graphs'),
  (3, 2, NULL, 1, 'Arrays'),
  (4, 2, NULL, 2, 'Graphs');

INSERT INTO list_item (lid, pos, rid, gid, tier) VALUES
  (1, 1, 1, 1, 1), (1, 2, 2, 1, 1), (1, 3, 3, 1, 1), (1, 4, 4, 1, 1), (1, 5, 5, 2, 1),
  (2, 1, 1, 3, 1), (2, 2, 2, 3, 1), (2, 3, 3, 3, 1), (2, 4, 5, 4, 1),
  (3, 1, 7, NULL, 1), (3, 2, 8, NULL, 1),
  (4, 1, 10, NULL, 1), (4, 2, 11, NULL, 1),
  (5, 1, 12, NULL, 1), (5, 2, 13, NULL, 1),
  (6, 1, 14, NULL, 1), (6, 2, 15, NULL, 1),
  (7, 1, 16, NULL, 1), (7, 2, 17, NULL, 1), (7, 3, 18, NULL, 1), (7, 4, 19, NULL, 1),
  (8, 1, 20, NULL, 1), (8, 2, 21, NULL, 1),
  (9, 1, 9, NULL, 1);
""")

diff_name = {1: "easy", 2: "medium", 3: "hard", 4: "expert"}
for rid, qid, cat, track, topic, title, summary, diff, answer in cur.execute(
    "SELECT rid, id, category_id, track_id, topic_id, title, summary, difficulty, answer FROM question"
).fetchall():
    if answer == "card":
        obj = {
            "id": qid, "title": title, "statement": summary,
            "answer": f"Clear explanation for {title}.",
            "points": ["Core mechanism", "Performance trade-off"],
            "theme": track, "difficulty": diff_name[diff],
        }
    elif answer == "story":
        obj = {
            "id": qid, "title": title, "statement": summary,
            "themes": [track], "difficulty": diff_name[diff],
            "followUps": [{"ask": "What would you do differently next time?", "listenFor": "Reflection and concrete change."}],
            "rubric": [{"skill": "Ownership", "strong": "Clear personal actions and measurable outcome.", "weak": "Vague team generalities."}],
        }
    elif cat == "system-design":
        obj = {
            "id": qid, "title": title, "track": track, "category": topic,
            "difficulty": diff_name[diff],
            "statement": f"{summary}\n\nSupport 100M daily active users with low read latency and high availability.",
            "solution": {"present": True},
            "chapter": {
                "steps": [
                    {"step": 1, "title": "Requirements & API", "minutes": "5 min", "html": "<p>Define write and read endpoints, traffic estimates, and SLAs.</p>"},
                    {"step": 2, "title": "Core Architecture", "minutes": "15 min", "html": "<p>Stateless API servers, Redis read-through cache, and partitioned storage.</p>"},
                ]
            },
        }
    elif qid == "two-sum":
        obj = {
            "id": qid, "title": title, "summary": summary, "difficulty": diff_name[diff],
            "topics": {"primary": topic, "also": []},
            "statement": "Given an integer array `nums` and an integer `target`, return the two indices whose values add up to `target`.\n\n### Constraints\n\n- `2 <= nums.length <= 10^4`\n- Exactly one valid answer exists.",
            "signature": {
                "kind": "function", "name": "two_sum",
                "params": [{"name": "nums", "type": "list<int>"}, {"name": "target", "type": "int"}],
                "returns": "list<int>",
            },
            "tests": {
                "examples": [
                    {"id": "ex1", "args": {"nums": [2, 7, 11, 15], "target": 9}, "expected": [0, 1], "explain": "nums[0] + nums[1] == 9."},
                    {"id": "ex2", "args": {"nums": [3, 2, 4], "target": 6}, "expected": [1, 2], "explain": "nums[1] + nums[2] == 6."},
                ],
                "hidden": [],
            },
            "solutions": {
                "approaches": [
                    {
                        "id": "hash-map", "name": "One-pass hash map",
                        "idea": "Store each seen value's index and look up target - value in O(1).",
                        "time": "O(n)", "space": "O(n)", "optimal": True,
                        "code": {
                            "python": "def two_sum(nums: list[int], target: int) -> list[int]:\n    seen = {}\n    for i, x in enumerate(nums):\n        need = target - x\n        if need in seen:\n            return [seen[need], i]\n        seen[x] = i\n    return []\n",
                        },
                    }
                ]
            },
        }
    else:
        obj = {
            "id": qid, "title": title, "summary": summary, "difficulty": diff_name[diff],
            "topics": {"primary": topic, "also": []},
            "statement": f"{summary}\n\n### Example\n\n```\nInput: nums = [2, 7, 11, 15], target = 9\nOutput: [0, 1]\n```\n\n### Constraints\n\n- `2 <= nums.length <= 10^4`\n- Only one valid answer exists.",
        }
    cur.execute("INSERT INTO question_page (rid, page) VALUES (?, ?)", (rid, page_blob(obj)))

cur.executescript("""
INSERT INTO question_fts(question_fts) VALUES ('rebuild');
INSERT INTO company_fts(company_fts) VALUES ('rebuild');
""")
conn.commit()
conn.close()
PY
fi

DOTNET_BIN="$(command -v dotnet || true)"
if [ -x "$HOME/.dotnet/dotnet" ]; then
  DOTNET_BIN="$HOME/.dotnet/dotnet"
  export DOTNET_ROOT="$HOME/.dotnet"
fi
if [ -z "$DOTNET_BIN" ]; then
  echo "tour.sh: no dotnet in ~/.dotnet or on PATH" >&2
  exit 1
fi

if [ "$BUILD" -eq 1 ]; then
  if [ "${OPENGRIND_NO_RESTORE:-0}" = "1" ] && [ -f "$REPO_ROOT/linux/OpenGrind.App/obj/project.assets.json" ]; then
    "$DOTNET_BIN" build "$REPO_ROOT/linux/OpenGrind.App/OpenGrind.App.csproj" --no-restore -v q
  else
    "$DOTNET_BIN" build "$REPO_ROOT/linux/OpenGrind.App/OpenGrind.App.csproj" -v q
  fi
fi

APP_BIN="$REPO_ROOT/linux/OpenGrind.App/bin/Debug/net10.0/OpenGrind"
if [ ! -x "$APP_BIN" ]; then
  APP_BIN="$REPO_ROOT/linux/OpenGrind.App/bin/Debug/net10.0/OpenGrind.dll"
fi

run_app() {
  local args=("$@")
  export OPENGRIND_OFFLINE_TOUR=1
  if [ "$LIVE_CEF" -eq 1 ]; then
    export OPENGRIND_LIVE_CEF=1
    export OPENGRIND_WEBVIEW_ARGS="${OPENGRIND_WEBVIEW_ARGS:---disable-gpu --disable-gpu-compositing}"
  else
    unset OPENGRIND_LIVE_CEF || true
  fi
  export LIBGL_ALWAYS_SOFTWARE=1
  if [[ "$APP_BIN" == *.dll ]]; then
    xvfb-run -a -s "-screen 0 1920x1080x24" "$DOTNET_BIN" "$APP_BIN" "${args[@]}"
  else
    xvfb-run -a -s "-screen 0 1920x1080x24" "$APP_BIN" "${args[@]}"
  fi
}

check_caption_file() {
  local file="$1"
  if [ ! -f "$file" ]; then
    echo "tour.sh: missing $file" >&2
    return 1
  fi
  local overlaps
  overlaps="$(tail -n +2 "$file" | grep -c . || true)"
  if [ "$overlaps" -gt 0 ]; then
    echo "tour.sh: caption overlap(s) detected in $file:" >&2
    cat "$file" >&2
    return 1
  fi
}

check_nav_file() {
  local file="$1"
  if [ ! -f "$file" ]; then
    echo "tour.sh: missing $file" >&2
    return 1
  fi
  local passes fails
  passes="$(grep -c '^PASS ' "$file" || true)"
  fails="$(grep -c '^FAIL ' "$file" || true)"
  echo "navigation-check: $passes passed, $fails failed"
  if [ "$fails" -gt 0 ] || [ "$passes" -eq 0 ]; then
    cat "$file" >&2
    return 1
  fi
}

case "$MODE" in
  shell)
    run_app --shell-tour "--data-root=$DATA_ROOT" "--snapshots=$SNAPSHOTS" --no-credential-store
    cp "$SNAPSHOTS/caption-check.txt" "$SNAPSHOTS/caption-check-shell.txt"
    check_caption_file "$SNAPSHOTS/caption-check-shell.txt"

    run_app --shell-tour --tour-others "--data-root=$DATA_ROOT" "--snapshots=$SNAPSHOTS" --no-credential-store
    check_caption_file "$SNAPSHOTS/caption-check.txt"
    check_nav_file "$SNAPSHOTS/navigation-check.txt"
    ;;
  others)
    run_app --shell-tour --tour-others "--data-root=$DATA_ROOT" "--snapshots=$SNAPSHOTS" --no-credential-store
    check_caption_file "$SNAPSHOTS/caption-check.txt"
    check_nav_file "$SNAPSHOTS/navigation-check.txt"
    ;;
  shared)
    run_app "--tour=$TOUR_FILE" "--data-root=$DATA_ROOT" "--snapshots=$SNAPSHOTS" --no-credential-store
    check_caption_file "$SNAPSHOTS/caption-check.txt"
    ;;
esac

PNG_COUNT="$(find "$SNAPSHOTS" -maxdepth 1 -name '*.png' | wc -l | tr -d ' ')"
echo "tour.sh ($MODE): ok — $PNG_COUNT PNG screenshot(s) in $SNAPSHOTS"
