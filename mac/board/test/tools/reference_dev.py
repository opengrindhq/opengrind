#!/usr/bin/env python3
"""Two commands of `opengrind dev`, answered by the Python reference instead of the app, over the same JSON lines, so a script
can swap one for the other without a Swift build (mac/board/test/tools/needs.mjs --reader python).

  python3 mac/board/test/tools/reference_dev.py cues < lines.jsonl
      as `opengrind dev cues` (mac/Sources/OpenGrindCLI/Commands/DevCuesCommand.swift): each line {inner, now} in, the
      answer of jobs/verify/figure_reading.py's cue_read out as {tag, drops, counts}, or {error}. A now left without has,
      can, held, said or counts gets the command's defaults: nothing, this build's client verbs, none, none and zero.
  python3 mac/board/test/tools/reference_dev.py sheet [--room ROOM]... < facts.jsonl
      as `opengrind dev sheet`: each line {id, facts} in, one line {id, room, verbs, when, text} out for each room (every room
      when none is named), rendered by mac/tools/board-bench/sheet.py with this build's client verbs."""
import argparse
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[4]
sys.path.insert(0, str(ROOT / "jobs" / "verify"))
sys.path.insert(0, str(ROOT / "mac" / "tools" / "board-bench"))

NOTHING = {"tests": False, "estimates": False, "figures": False, "stages": False}


def cues():
    import figure_reading as fr
    for line in sys.stdin:
        if not line.strip():
            continue
        try:
            given = json.loads(line)
            now = dict(given["now"])
            if now.get("room") not in fr.ff.CUES["rights"]["rooms"]:
                raise ValueError(f"no room {now.get('room')!r}")
            now.setdefault("has", NOTHING)
            now.setdefault("can", fr.CLIENT["verbs"])
            now.setdefault("held", [])
            now.setdefault("said", [])
            now.setdefault("counts", {"cues": 0, "points": 0})
            out = fr.cue_read(given["inner"], now)
        except Exception as error:  # noqa: BLE001 - a line that can't be read answers {error}, as the command does
            out = {"error": str(error)}
        print(json.dumps(out, sort_keys=True, ensure_ascii=False))


def sheet(rooms):
    import sheet as sh
    verbs = json.loads((ROOT / "formats" / "client.json").read_text())["verbs"]
    rows = [json.loads(line) for line in sys.stdin if line.strip()]
    for row in rows:
        for room in rooms or sh.ROOMS:
            text = sh.Session(row["facts"], room, verbs).text()
            print(json.dumps({"id": row["id"], "room": room, "verbs": verbs, "when": "always", "text": text}, ensure_ascii=False))


def main():
    ap = argparse.ArgumentParser()
    sub = ap.add_subparsers(dest="cmd", required=True)
    sub.add_parser("cues")
    p = sub.add_parser("sheet")
    p.add_argument("--room", action="append", default=[])
    a = ap.parse_args()
    cues() if a.cmd == "cues" else sheet(a.room)


if __name__ == "__main__":
    main()
