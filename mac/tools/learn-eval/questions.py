#!/usr/bin/env python3
"""Count the teacher's questions in saved Learn lessons. No model is called; standard library only.

  questions.py [--json FILE] [--all] [--min-replies N] <session dir or a folder of them>...

A session directory is the app's (config.json, transcript.json, events.jsonl); a simulation's output directory is the same.
Only Learn lessons are read, and by default only Socratic ones (`--all` takes walkthroughs too).

For each lesson it prints: the teacher's replies and how many end in a question; questions per step (from the lesson's
step events, else per stage); questions asked within two teacher replies after the learner was lost (a turn from LOST below,
or a silence of a minute or more after a teacher's reply); teacher questions answered with confusion; and long silences
after a question. `--json` writes the same per lesson, with every teacher question, for the judge (judge.py) and a tally.

The engine has its own list of lost phrases for its lost switch. The two should agree: change one, change the other.
"""
import argparse
import json
import re
import sys
from pathlib import Path

# What a learner says when they are lost, as the app's lost switch reads it (LostSettings.lostPhrases and lostTurns in
# mac/Sources/OpenGrindCore/Engine/LostSignals.swift). Matched case-insensitively on a whole learner turn, curly quotes made
# plain. "What does that mean?" counts only as the whole turn: "what does hashing mean" is a doubt about one word.
LOST = [
    r"\b(?:i )?(?:really )?(?:don'?t|do not) know\b",
    r"\bno (?:idea|clue)\b",
    r"\b(?:didn'?t|did not|don'?t|do not) (?:get|understand)\b",
    r"\b(?:didn'?t|did not|don'?t) follow\b",
    r"\b(?:can'?t|cannot|couldn'?t|unable to|not able to) follow\b",
    r"\bnot following\b",
    r"\b(?:i'?m|i am) (?:lost|confused)\b",
    r"\b(?:this|that'?s) (?:is )?confusing\b",
    r"\blost me\b",
    r"\bwhat (?:do|did) you mean\b",
    r"^\W*(?:(?:okay|ok|so|um|uh|hmm|well|sorry),?\s+)*what(?: does (?:that|this|it) mean)?\W*$",
    r"\bwhat are we (?:trying to|solving)\b",
    r"\b(?:can|could) you repeat\b",
    r"\brepeat the question\b",
    r"\bwhat(?:'s| is| was) the question\b",
    r"\bwhat are you asking\b",
    r"\bwait,? what\b",
]
LOST_RE = re.compile("|".join(LOST), re.IGNORECASE)
LONG_SILENCE = 60.0  # seconds
AFTER_LOST = 2  # teacher replies


def plain(text):
    return text.replace("’", "'").replace("‘", "'").replace("“", '"').replace("”", '"')


def is_lost(text):
    return bool(LOST_RE.search(plain(text)))


def ends_in_question(text):
    t = re.sub(r"\[[^\]]*\]", "", text).strip().rstrip("\"')]} ")
    return t.endswith("?")


def read_json(path):
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except (OSError, ValueError):
        return None


def read_events(path):
    out = []
    if not path.exists():
        return out
    for line in path.read_text(encoding="utf-8", errors="replace").splitlines():
        try:
            e = json.loads(line)
        except ValueError:
            continue
        kind = e.get("kind")
        if isinstance(kind, dict) and kind:
            name = next(iter(kind))
            out.append((e.get("t", 0.0), name, kind[name]))
    return out


def question_of(config):
    p = config.get("problem")
    return p.get("id") if isinstance(p, dict) else p


def lesson_dirs(paths):
    for p in map(Path, paths):
        if (p / "config.json").exists():
            yield p
        elif p.is_dir():
            yield from sorted(d for d in p.iterdir() if (d / "config.json").exists())


def load(d, include_walkthrough=False):
    """One lesson as a list of turns, or None when it isn't a Learn lesson with a transcript."""
    config = read_json(d / "config.json") or {}
    if config.get("kind") != "learn":
        return None
    teaching = config.get("teaching") or "socratic"
    if teaching == "walkthrough" and not include_walkthrough:
        return None
    transcript = read_json(d / "transcript.json")
    if not isinstance(transcript, list):
        return None
    events = read_events(d / "events.jsonl")
    steps = [(t, f"{k.get('number')}. {k.get('title', '')}".strip()) for t, n, k in events if n == "lessonStep"]
    stepped = bool(steps)
    if not stepped:
        steps = [(t, k.get("to", "?")) for t, n, k in events if n == "phaseChanged" and k.get("to") not in ("ended", None)]
    turns = []
    for u in sorted(transcript, key=lambda u: u.get("start", 0)):
        text = (u.get("text") or "").strip()
        who = {"interviewer": "teacher", "candidate": "learner"}.get(u.get("speaker"), "event")
        if not text:
            continue
        if who == "learner" and turns and turns[-1]["who"] == "learner":
            turns[-1]["text"] += " " + text
            turns[-1]["end"] = u.get("end", turns[-1]["end"])
            continue
        turns.append({"who": who, "start": u.get("start", 0.0), "end": u.get("end", u.get("start", 0.0)), "text": text})
    return {"id": d.name, "dir": str(d), "question": question_of(config), "teaching": teaching, "stepped": stepped,
            "steps": steps, "turns": turns}


def step_at(steps, t):
    name = steps[0][1] if steps else "-"
    for at, s in steps:
        if at <= t + 0.5:
            name = s
    return name


def measure(lesson):
    turns, steps = lesson["turns"], lesson["steps"]
    replies = [i for i, u in enumerate(turns) if u["who"] == "teacher"]
    learner = [i for i, u in enumerate(turns) if u["who"] == "learner"]
    end = max((u["end"] for u in turns), default=0.0)

    def next_learner(i):
        return next((j for j in learner if j > i), None)

    # Lost: a learner turn from the list, or a minute or more after a teacher's reply before the learner spoke again.
    signals = []
    for j in learner:
        if is_lost(turns[j]["text"]):
            signals.append({"at": turns[j]["end"], "kind": "said", "text": turns[j]["text"][:200]})
    seen_gap = set()
    for i in replies:
        j = next_learner(i)
        speaks = turns[j]["start"] if j is not None else end
        if j in seen_gap:
            continue
        if speaks - turns[i]["end"] >= LONG_SILENCE:
            seen_gap.add(j)
            signals.append({"at": turns[i]["end"] + LONG_SILENCE, "kind": "silence",
                            "text": f"silent {round(speaks - turns[i]['end'])} s"})
    signals.sort(key=lambda s: s["at"])
    after_lost = set()
    for s in signals:
        for i in [i for i in replies if turns[i]["start"] >= s["at"] - 0.01][:AFTER_LOST]:
            after_lost.add(i)

    questions, per_step = [], {}
    for name in [s for _, s in steps] or ["-"]:
        per_step.setdefault(name, {"replies": 0, "questions": 0})
    for i in replies:
        u = turns[i]
        step = step_at(steps, u["start"])
        row = per_step.setdefault(step, {"replies": 0, "questions": 0})
        row["replies"] += 1
        if not ends_in_question(u["text"]):
            continue
        row["questions"] += 1
        j = next_learner(i)
        speaks = turns[j]["start"] if j is not None else end
        questions.append({
            "turn": i, "at": round(u["start"], 1), "step": step, "text": u["text"],
            "afterLost": i in after_lost,
            "answeredWithConfusion": j is not None and is_lost(turns[j]["text"]),
            "silenceAfter": round(speaks - u["end"]) if speaks - u["end"] >= LONG_SILENCE else 0,
            "answer": turns[j]["text"][:300] if j is not None else None,
        })
    n = len(replies)
    q = len(questions)
    return {
        "id": lesson["id"], "dir": lesson["dir"], "question": lesson["question"], "teaching": lesson["teaching"],
        "minutes": round(end / 60, 1), "replies": n, "endsInQuestion": q, "share": round(q / n, 2) if n else 0.0,
        "stepsFrom": "lessonStep" if lesson["stepped"] else "stage",
        "steps": [{"step": k, **v} for k, v in per_step.items() if v["replies"]],
        "lostSignals": [dict(s, at=round(s["at"], 1)) for s in signals],
        "repliesAfterLost": len(after_lost),
        "questionsAfterLost": sum(1 for x in questions if x["afterLost"]),
        "answeredWithConfusion": sum(1 for x in questions if x["answeredWithConfusion"]),
        "longSilencesAfterQuestion": sum(1 for x in questions if x["silenceAfter"]),
        "questions": questions,
    }


def tally(rows):
    replies = sum(r["replies"] for r in rows)
    q = sum(r["endsInQuestion"] for r in rows)
    return {"lessons": len(rows), "replies": replies, "endsInQuestion": q, "share": round(q / replies, 2) if replies else 0.0,
            "repliesAfterLost": sum(r["repliesAfterLost"] for r in rows),
            "questionsAfterLost": sum(r["questionsAfterLost"] for r in rows),
            "answeredWithConfusion": sum(r["answeredWithConfusion"] for r in rows),
            "longSilencesAfterQuestion": sum(r["longSilencesAfterQuestion"] for r in rows)}


def table(rows):
    head = "| lesson | min | replies | end in ? | share | max ? a step | ? after lost | answered confused | long silence after ? |"
    out = [head, "|" + "---|" * 9]
    for r in rows:
        most = max((s["questions"] for s in r["steps"]), default=0)
        out.append(f"| {r['id']} | {r['minutes']} | {r['replies']} | {r['endsInQuestion']} | {round(100 * r['share'])}% | {most} | "
                   f"{r['questionsAfterLost']} of {r['repliesAfterLost']} | {r['answeredWithConfusion']} | {r['longSilencesAfterQuestion']} |")
    t = tally(rows)
    out.append(f"| **all {t['lessons']}** | | {t['replies']} | {t['endsInQuestion']} | {round(100 * t['share'])}% | | "
               f"{t['questionsAfterLost']} of {t['repliesAfterLost']} | {t['answeredWithConfusion']} | {t['longSilencesAfterQuestion']} |")
    return "\n".join(out)


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("paths", nargs="+")
    ap.add_argument("--json", help="write the per-lesson results and the tally here")
    ap.add_argument("--all", action="store_true", help="walkthroughs too")
    ap.add_argument("--min-replies", type=int, default=1, help="skip lessons with fewer teacher replies")
    ap.add_argument("--steps", action="store_true", help="print questions per step under each lesson")
    a = ap.parse_args()
    rows = []
    for d in lesson_dirs(a.paths):
        lesson = load(d, a.all)
        if lesson is None:
            continue
        r = measure(lesson)
        if r["replies"] >= a.min_replies:
            rows.append(r)
    if not rows:
        sys.exit("no Learn lessons found")
    print(table(rows))
    if a.steps:
        for r in rows:
            print(f"\n{r['id']} (steps from {r['stepsFrom']}):")
            for s in r["steps"]:
                print(f"  {s['questions']:3d} of {s['replies']:3d}  {s['step']}")
    if a.json:
        Path(a.json).write_text(json.dumps({"lessons": rows, "tally": tally(rows)}, indent=1), encoding="utf-8")


if __name__ == "__main__":
    main()
