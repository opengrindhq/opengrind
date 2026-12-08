#!/usr/bin/env python3
"""prepare_help.py <dir>: everything help's simulated sessions read, with no model call and no key.

Draws the sample (help_sample.py) into <dir>, builds a catalog of just those questions, then runs `opengrind simulate
--help-seed` on each against capture.py, the fake OpenAI-compatible server, to record the exact system prompt the app
gives help's teacher and the first turn as the app sends it. Then the dry check: each first turn must hold the join note
and the seed's work, and a wrong solution's run must have failed. Prints the Workflow tool's args for workflow-help.js.

Run it with the repo's .venv (PyYAML), after `swift build --product opengrind` in mac/.
"""
import json
import os
import re
import signal
import subprocess
import sys
import time
from pathlib import Path

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
CLI = REPO / "mac" / ".build" / "debug" / "opengrind"
PORT = 18933
JOIN = "[you join their practice attempt: they asked for help]"


def capture(s, x):
    cap, run = x / f"cap-{s['id']}", x / f"run-{s['id']}"
    subprocess.run(["rm", "-rf", str(cap), str(run)], check=True)
    server = subprocess.Popen([sys.executable, "-I", str(HERE / "capture.py"), str(PORT), str(cap)],
                              stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    time.sleep(1)
    try:
        cmd = [str(CLI), "simulate", "--problem", s["question"], "--help-seed", s["seed"], "--persona", "struggling",
               "--data-dir", str(x / "data"), "--catalog-dir", str(x / "catalog"), "--provider", "custom",
               "--local-url", f"http://127.0.0.1:{PORT}/v1", "--local-model", "fake", "--candidate-provider", "custom",
               "--candidate-model", "fake", "--thinker", "off", "--no-report", "--typed", "--max-moves", "2", "--quiet",
               "--no-board-page", "--language", s["language"], "--out", str(run)]
        if s.get("buildFormat"):
            cmd += ["--build-format", s["buildFormat"]]
        cmd += ["--help-run"] if s["helpRun"] else ["--no-run"]
        env = {k: v for k, v in os.environ.items() if not k.endswith("_API_KEY")}
        done = subprocess.run(cmd, capture_output=True, text=True, timeout=300, env=env)
        if done.returncode:
            sys.exit(f"{s['id']}: simulate failed\n{done.stdout[-2000:]}\n{done.stderr[-2000:]}")
    finally:
        server.send_signal(signal.SIGTERM)
        server.wait()
    talker = json.load(open(sorted(cap.glob("*-talker.json"))[0]))
    system = "\n\n".join(m["content"] if isinstance(m["content"], str) else json.dumps(m["content"])
                         for m in talker["messages"] if m["role"] == "system")
    users = [m for m in talker["messages"] if m["role"] == "user"]
    first = "\n\n".join(c if isinstance(c := m["content"], str) else "\n".join(p.get("text", "") for p in c) for m in users)
    (x / "prompts" / f"teacher-{s['id']}.txt").write_text(system, encoding="utf-8")
    (x / "prompts" / f"firststate-{s['id']}.txt").write_text(first, encoding="utf-8")
    return system, first, run


def check(s, system, first, run):
    """The dry check: what must be in the captured first turn for this starting point."""
    seed = json.load(open(s["seed"]))
    problems = []
    if JOIN not in first:
        problems.append("no join note")
    if "<interviewer_state>" not in first:
        problems.append("no live state")
    code_lines = [l.strip() for l in seed["code"].splitlines() if l.strip() and not l.startswith("=== ")]
    if s["format"] in ("dsa", "sql", "build") and s["start"] != "blank":
        missing = [l for l in code_lines if l not in first]
        if missing:
            problems.append(f"{len(missing)} of the seed's {len(code_lines)} code lines not in the first turn, e.g. {missing[0]!r}")
    if s["helpRun"] and not re.search(r"Last test run \([^)]*\): \d+/\d+ tests passed; failing: ", first):
        problems.append("no failing run in the first turn")
    if seed.get("hints") and not re.search(r"Hints given: (?!none)", first):
        problems.append("the opened hint is not in the first turn")
    if s["format"] == "story" and "their story's fields are empty" not in first:
        problems.append("the empty story is not in the first turn")
    if s["format"] == "card" and "The card's answer: hidden" not in first:
        problems.append("the hidden answer is not in the first turn")
    if s["start"] == "missing" and not re.search(r"Stage: high-level design", first):
        problems.append("a drawing did not join at the high-level design")
    return problems


def main():
    x = Path(sys.argv[1]).resolve()
    (x / "prompts").mkdir(parents=True, exist_ok=True)
    py = sys.executable
    subprocess.run([py, str(HERE / "help_sample.py"), str(x)], check=True)
    sample = json.load(open(x / "sample.json"))
    ids = ",".join(s["question"] for s in sample["sessions"])
    subprocess.run([py, str(REPO / "jobs" / "build" / "build.py"), str(x / "catalog"), f"--ids={ids}"], check=True,
                   env={**os.environ, "PYTHONHASHSEED": "0"}, stdout=subprocess.DEVNULL)
    failed = False
    for s in sample["sessions"]:
        system, first, run = capture(s, x)
        problems = check(s, system, first, run)
        failed |= bool(problems)
        print(f"{s['id']:15s} teacher {len(system):6d} chars, first turn {len(first):5d}  {'; '.join(problems) or 'ok'}")
        # The first turn stays in its file (the teacher reads it); the args carry what later turns repeat from it.
        s["firstStateFile"] = str(x / "prompts" / f"firststate-{s['id']}.txt")
        s["opening"] = first.split("<interviewer_state>")[0].strip()
        s["carried"] = [l for l in first.split("\n") if re.match(r"(Hints given:|Solution:|The card's answer:)", l)]
        s["stage0"] = (re.search(r"^Stage: ([^,]+),", first, re.M) or [None, "help"])[1]
        s["lastRunLine"] = next((l for l in first.split("\n") if l.startswith("Last test run")), None)
        s["code"] = json.load(open(s["seed"]))["code"]
        if not s["code"] and s["format"] in ("dsa", "sql", "build"):
            # A blank editor holds the starter, as simulate put it there: its first code snapshot.
            s["code"] = sorted((run / "code").iterdir())[0].read_text(encoding="utf-8")
        s["stage"] = (json.load(open(s["seed"])).get("build") or {}).get("stage")
    args = {"dir": str(x / "prompts"), "out": str(x / "transcripts"), "runs": str(x / "runs"), "cli": str(CLI),
            "catalog": str(x / "catalog"), "sample": sample["sessions"], "maxTeacher": 8, "maxLearner": 8,
            "teacherModel": "sonnet", "learnerModel": "haiku", "judgeModel": "sonnet"}
    (x / "help-args.json").write_text(json.dumps(args, indent=1), encoding="utf-8")
    print(f"args for workflow-help.js: {x / 'help-args.json'}")
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
