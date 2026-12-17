#!/usr/bin/env python3
"""Writes coding (DSA) or SQL questions with agents, the run that "Writing it with agents" in docs/writing-coding.md and
docs/writing-sql.md describes.

    jobs/local/local.sh write <kind> <id>... [--lanes N] [--work DIR]

kind: dsa or sql. Each question is written in this checkout, in its own folder only:
  1. the writer, one session, following its guide's "The writer's steps";
  2. the first reader, which sees only the sheets, renamed 01.png, 02.png...;
  3. for a coding question, the step reviewer, which reads every sheet against the code;
  4. the fixes, in the writer's own session, then the first reader again;
  5. `jobs/local/local.sh check <id>`, with one more fix round in the writer's session if it fails.
Nothing is committed or pushed. Look at the sheets in --work/<id>/sheets2 yourself, then open the pull request.

Each stage saves its reply in --work/<id>/, so a run cut off by a usage limit is resumed by running the same command again.
Delete a question's folder there to write it again from the start. --lanes writes that many questions at once.
The CLI is `claude` on the PATH, or the file CLAUDE_BIN names; it runs on your Claude plan, and ANTHROPIC_API_KEY is never
passed to it. When the plan's limit is reached, the stage waits ten minutes and tries again.
Sheets need Playwright: `npm ci` in mac/board, then `npx playwright install chromium`.
"""
import argparse
import datetime
import json
import os
import shutil
import subprocess
import sys
import tempfile
import threading
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
GUIDE = {"dsa": "docs/writing-coding.md", "sql": "docs/writing-sql.md"}
MODEL = {"dsa": "opus", "sql": "sonnet"}  # the writer; checked against hand-finished questions, side by side
LIMIT_WORDS = ("usage limit", "rate limit", "limit reached", "hit your limit", "out of extra usage")
TOOLS = ["--allowedTools", "Read", "Write", "Edit", "Glob", "Grep", "Bash"]
LOCK = threading.Lock()

READER = {
    "dsa": "Read every PNG in this folder. They step through one approach to a coding question. Without guessing from the "
           "question's name: what does the approach do at each step, and why does it never miss the answer? Then list any "
           "step you couldn't follow.",
    "sql": "Read every PNG in this folder. They step through the answer to an SQL question. Without guessing from the "
           "question's name: what does the query do at each step, and why does it give exactly the right rows? Then list "
           "any step you couldn't follow.",
}


class Run:
    def __init__(self, work):
        self.work = work
        self.env = {k: v for k, v in os.environ.items() if k != "ANTHROPIC_API_KEY"}
        self.env.setdefault("PYTHON", sys.executable)
        self.cli = os.environ.get("CLAUDE_BIN") or shutil.which("claude")
        if not self.cli:
            raise SystemExit("no Claude Code CLI: put `claude` on the PATH or name the file in CLAUDE_BIN")

    def log(self, line):
        s = f"{datetime.datetime.now():%H:%M:%S} {line}"
        with LOCK, open(self.work / "run.log", "a") as f:
            f.write(s + "\n")
        print(s, flush=True)

    def claude(self, qid, stage, model, effort, prompt, cwd, extra=(), resume=None):
        """One headless call: (reply, session id). Waits out a usage limit; any other failure stops the question."""
        while True:
            cmd = [self.cli, "-p", prompt, "--model", model, "--output-format", "json"]
            if effort:
                cmd += ["--effort", effort]
            if resume:
                cmd += ["--resume", resume]
            cmd += list(extra)
            t0 = time.time()
            p = subprocess.run(cmd, cwd=cwd, capture_output=True, text=True, env=self.env)
            out = p.stdout.strip()
            try:
                d = json.loads(out.splitlines()[-1]) if out else {}
            except json.JSONDecodeError:
                d = {}
            reply = (d.get("result") or "").strip()
            minutes = (time.time() - t0) / 60
            u = d.get("usage") or {}
            with LOCK, open(self.work / "usage.tsv", "a") as f:  # a resumed session's cost includes its earlier calls
                f.write("\t".join(map(str, [qid, stage, model, effort or "", u.get("input_tokens", ""),
                    u.get("output_tokens", ""), u.get("cache_read_input_tokens", ""), u.get("cache_creation_input_tokens", ""),
                    d.get("total_cost_usd", ""), f"{minutes:.1f}", "ok" if reply else "failed"])) + "\n")
            if p.returncode == 0 and not d.get("is_error") and reply:
                self.log(f"{qid} {stage} done in {minutes:.1f} min")
                return reply, d.get("session_id")
            said = (reply + p.stderr[-1500:]).lower()
            if any(w in said for w in LIMIT_WORDS):
                self.log(f"{qid} {stage}: usage limit, trying again in 10 min")
                time.sleep(600)
                continue
            raise RuntimeError(f"{stage} failed: {said[:400]}")


def sh(cmd, env):
    return subprocess.run(cmd, cwd=ROOT, capture_output=True, text=True, env=env)


def saved(lane, name, fn):
    """A stage's reply, from its file when an earlier run already got it."""
    f = lane / f"{name}.txt"
    if f.exists():
        return f.read_text()
    out = fn()
    f.write_text(out)
    return out


def sheets(run, qid, lane, n):
    """Builds the question and draws every step of every picture; returns the sheets' folder."""
    out, built = lane / f"sheets{n}", lane / f"built{n}"
    shutil.rmtree(out, ignore_errors=True)
    shutil.rmtree(built, ignore_errors=True)
    b = sh([run.env["PYTHON"], "jobs/build/build.py", str(built), f"--ids={qid}"], run.env)
    if b.returncode:
        raise RuntimeError(f"the build failed: {(b.stdout + b.stderr)[-600:]}")
    r = sh(["node", "mac/board/tools/sheets.mjs", str(built / "q" / f"{qid}.json"), str(out)], run.env)
    if not list(out.glob("*.png")):  # without Playwright only HTML comes out, and a reader would judge an empty folder
        raise RuntimeError(f"no PNG sheets in {out}: {(r.stdout + r.stderr)[-600:]}")
    return out


def check(run, qid):
    r = sh(["jobs/local/local.sh", "check", qid], {**run.env, "CHECK_NO_FULL_BUILD": "1"})
    return f"rc={r.returncode}\n" + (r.stdout + r.stderr)[-4000:]


def write(run, kind, qid):
    folder = f"catalog/questions/{kind}/{qid}"
    if not (ROOT / folder).is_dir():
        raise RuntimeError(f"no folder {folder}")
    model, guide = MODEL[kind], GUIDE[kind]
    lane = run.work / qid
    tmp = lane / "scratch"
    tmp.mkdir(parents=True, exist_ok=True)
    access = TOOLS + ["--add-dir", str(tmp)]

    sess = lane / "session.txt"
    if not sess.exists():
        prompt = (f"Write the question {folder}/ by \"The writer's steps\" in {guide}, and follow them to the end. The repo "
                  f"is the current folder; change only that question's folder. Run python with \"$PYTHON\". Don't run git. "
                  f"Wherever a step writes to /tmp, use {tmp} instead.")
        reply, sid = run.claude(qid, "writer", model, "high", prompt, ROOT, access)
        (lane / "writer.txt").write_text(reply)
        sess.write_text(sid)
    sid = sess.read_text().strip()

    def reader(n):
        shown = lane / f"read{n}"  # numbered in picture order, so no file name gives the answer away
        shutil.rmtree(shown, ignore_errors=True)
        shown.mkdir()
        for i, p in enumerate(sorted(sheets(run, qid, lane, n).glob("*.png"))):
            shutil.copy(p, shown / f"{i + 1:02d}.png")
        return run.claude(qid, f"reader{n}", "haiku", None, READER[kind], shown, ["--allowedTools", "Read"])[0]

    first = saved(lane, "reader1", lambda: reader(1))
    review = ""
    if kind == "dsa":
        review = saved(lane, "reviewer", lambda: run.claude(qid, "reviewer", "sonnet", "medium",
            f"You review the step pictures of the coding question {folder}. The sheets are PNGs in {lane}/sheets1, one per "
            f"picture, every step side by side. Read {guide}, \"Make every step teach\" and \"Look at every step\", then the "
            f"question's code in {folder}/solutions/ and its figures.yaml. Read every sheet against the code with every question "
            f"of \"Look at every step\". Then read {folder}/statement.md against question.yaml (signature, constraints) and the "
            f"tests' inputs, by \"The statement\" in the same guide: every claim that is false, missing or needlessly hard to "
            f"read. Don't change files. Reply with a numbered list: picture, step, what is wrong, the fix, blocking or not. If "
            f"nothing is wrong, reply PASS.", ROOT, ["--allowedTools", "Read", "Glob", "Grep", "Bash", "--add-dir", str(lane)])[0])
    saved(lane, "fix", lambda: run.claude(qid, "fix", model, "high",
        f"Readers looked at your pictures. A first reader who saw only the sheets, renamed, said:\n\n{first}\n\n"
        + (f"A step reviewer said:\n\n{review}\n\n" if review else "")
        + "Fix every blocking point, and any step the first reader couldn't follow or got wrong, by changing the picture, not "
          "the text. Redraw and read every step you changed; jobs/local/local.sh check must pass again. If nothing needs "
          "fixing, change nothing. Reply in under 120 words: what you fixed.", ROOT, access, resume=sid)[0])
    saved(lane, "reader2", lambda: reader(2))
    result = saved(lane, "check", lambda: check(run, qid))
    if not result.startswith("rc=0"):
        saved(lane, "checkfix", lambda: run.claude(qid, "checkfix", model, "high",
            f"jobs/local/local.sh check {qid} fails:\n\n{result}\n\nFix the cause in your question's folder, and only there. "
            "If the cause is outside it (a C++ compiler missing on this machine, say), change nothing and say so. Reply in "
            "under 80 words.", ROOT, access, resume=sid)[0])
        (lane / "check.txt").unlink()
        result = saved(lane, "check", lambda: check(run, qid))
    passed = result.startswith("rc=0")
    run.log(f"{qid} finished: check {'passes' if passed else 'FAILS, see ' + str(lane / 'check.txt')}; "
            f"the second reader's words are in {lane / 'reader2.txt'}, the sheets in {lane / 'sheets2'}")
    if not passed:
        raise RuntimeError("its check fails")


def main():
    ap = argparse.ArgumentParser(description="Write coding or SQL questions with agents.")
    ap.add_argument("kind", choices=sorted(MODEL))
    ap.add_argument("ids", nargs="+")
    ap.add_argument("--lanes", type=int, default=1, help="questions written at once (default 1)")
    ap.add_argument("--work", default=str(Path(tempfile.gettempdir()) / "opengrind-write"),
                    help="where each stage's reply and the sheets are saved")
    a = ap.parse_args()
    work = Path(a.work).resolve()
    work.mkdir(parents=True, exist_ok=True)
    run = Run(work)
    queue = [i for i in a.ids if i]
    failed = []

    def lane():
        while True:
            with LOCK:
                if not queue:
                    return
                qid = queue.pop(0)
            try:
                write(run, a.kind, qid)
            except Exception as e:  # one question's failure never stops the others
                run.log(f"{qid} stopped: {e}")
                failed.append(qid)

    threads = [threading.Thread(target=lane) for _ in range(max(1, a.lanes))]
    for t in threads:
        t.start()
    for t in threads:
        t.join()
    sys.exit(1 if failed else 0)


if __name__ == "__main__":
    main()
