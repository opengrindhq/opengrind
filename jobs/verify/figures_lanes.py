"""Proposes `lane` and `note` for the nodes of a design question's whole system, and writes them into figures.yaml in place.

    python jobs/verify/figures_lanes.py <question folder or id>... [--all] [--write] [--work DIR] [--jobs N] [--rules-only]

The two fields are in formats/question-figures.json (lanes): `lane: write | read` on each service and worker of the figure
`diagram`, and an optional short `note` on any of its nodes. The lane is decided by rules first, from the labels of the lines a
caller draws to the data stores (save, insert against read, lookup, serve); the Claude Code CLI, on the subscription, decides the
rest and writes the notes, reading the figure, every node's hover, the flows and the chapter.
The CLI is `claude` on the PATH, or the file CLAUDE_BIN names. ANTHROPIC_API_KEY is never passed to it.

Without --write it prints what it would add. Each question's answer is saved in --work (default: a folder under the system's temp
folder), so a run that stops can be run again without asking twice. A node that already has a lane or a note keeps it.
The file is edited as text, on the node's own line, so its formatting and comments stay as they are.
"""
import argparse
import concurrent.futures
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
QUESTIONS = ROOT / "catalog" / "questions" / "system-design"
CALLERS = ("service", "worker")
STORES = ("database", "storage", "cache", "search", "queue")
NOTE_MAX = 24
MODEL = "sonnet"
CHAPTER_MAX = 40000

WRITE = re.compile(r"\b(save[sd]?|writ(?:e|es|ten)|insert(?:s|ed)?|updat(?:e|es|ed)|publish(?:es|ed)?|put|puts|stor(?:e|es|ed)|upsert(?:s)?|"
                   r"append(?:s|ed)?|delet(?:e|es|ed)|remov(?:e|es|ed)|commit(?:s|ted)?|persist(?:s)?|enqueue(?:s|d)?|index(?:es|ed)?|"
                   r"record(?:s|ed)?|log(?:s|ged)?|emit(?:s)?|ack(?:s)?|flush(?:es)?|ingest(?:s)?|claim(?:s|ed)?|reserve(?:s|d)?)\b", re.I)
READ = re.compile(r"\b(read(?:s)?|get(?:s)?|look ?ups?|look up|fetch(?:es)?|quer(?:y|ies)|serv(?:e|es|ed)|load(?:s)?|list(?:s)?|find(?:s)?|"
                  r"scan(?:s)?|miss|hit|resolv(?:e|es)|retriev(?:e|es)|pull(?:s)?)\b", re.I)


# ---------------------------------------------------------------- reading

def figure_of(folder):
    """(the parsed diagram figure, its first line, the line after its last), or None."""
    path = Path(folder) / "figures.yaml"
    if not path.is_file():
        return None
    text = path.read_text(encoding="utf-8")
    doc = yaml.safe_load(text)
    if not isinstance(doc, dict):
        return None
    diagram = next((f for f in doc.get("figures", []) if f.get("id") == "diagram"), None)
    if not diagram or (diagram.get("network") or {}).get("style") != "system":
        return None
    lines = text.splitlines()
    start = next(i for i, line in enumerate(lines) if re.match(r"- id: diagram\s*$", line))
    end = next((i for i in range(start + 1, len(lines)) if re.match(r"- id: ", lines[i])), len(lines))
    return diagram, start, end


def flows_of(folder):
    """The numbered flows as short lines: who sends what to whom, with the detail."""
    doc = yaml.safe_load((Path(folder) / "figures.yaml").read_text(encoding="utf-8"))
    out = []
    for fig in doc["figures"]:
        seq = fig.get("sequence")
        if not seq or not seq.get("numbered"):
            continue
        out.append(f"Flow: {fig.get('title', fig['id'])}")
        for m in seq.get("messages", []):
            out.append(f"  {m.get('from')} -> {m.get('to', m.get('from'))}: {m.get('label', '')} | {m.get('detail', '')}".rstrip(" |"))
    return "\n".join(out)


def chapter_text(folder):
    html = (Path(folder) / "chapter.html").read_text(encoding="utf-8")
    text = re.sub(r"<(script|style)\b.*?</\1>", " ", html, flags=re.S)
    text = re.sub(r"<[^>]+>", " ", text)
    text = re.sub(r"&nbsp;", " ", text)
    text = re.sub(r"\s+", " ", text).strip()
    return text[:CHAPTER_MAX]


# ---------------------------------------------------------------- the rules

def rule_lane(node, nodes, edges):
    """'write', 'read' or None. Decides only when every line the node draws to a store says the same thing."""
    kinds = {n["id"]: n.get("kind") for n in nodes}
    seen = set()
    for e in edges:
        if e["from"] != node["id"] or kinds.get(e["to"]) not in STORES:
            continue
        if kinds.get(e["to"]) == "queue":
            return None   # a record of its own work sent to a queue isn't a write of data: the model judges these
        label = e.get("label", "")
        w, r = bool(WRITE.search(label)), bool(READ.search(label))
        if w == r:
            return None   # unlabeled, unknown, or both
        seen.add("write" if w else "read")
    return seen.pop() if len(seen) == 1 else None


# ---------------------------------------------------------------- the model

PROMPT = """You are labelling the parts of a system design diagram for a whiteboard.

The whiteboard draws the system left to right, from the clients to the stores, and puts the rows of the callers that write above those of the callers that only read. Give each of the parts below what is asked.

1. lane. Only for the parts listed under NEED A LANE. Answer "write" when the part changes data: it saves, inserts, updates, deletes, publishes, or queues the changes other parts depend on. Answer "read" when it only reads or serves: it looks up, fetches, computes an answer or relays one, and changes no data of the system. A part that does both is "write". A part that sends only a record of its own work (a click, a metric, a log line) to a queue is not writing for that. A part that takes in events or messages from a queue to update its own data, an index or a copy it keeps (a part that builds and keeps something from what arrives) is "write". A part that only passes calls on to other parts is judged by the calls it passes: write if they are mostly changes, read if they are mostly reads.

2. note. For any part, optional. A grey line drawn under the part's name, at most {max} characters, plain words, saying what the part does or holds, only where its name doesn't already say it. Examples of the sort of thing: "kept for days", "one copy per follower", "capped, per person", "split by user". Most stores and obvious services need none: leave them out. Give at most {cap} notes in all, only where a reader would otherwise wonder what the part does or holds. A note says something about this part, not about how the design behaves elsewhere. The note must follow from the hover text or the chapter, never be invented. Write a number only if the chapter states that very number. Never repeat the name, never name a website, no quotes inside the note, no colons.

The diagram.

PARTS (id | name | kind | what it does, as written):
{parts}

LINES (from -> to, label, async):
{lines}

{flows}

NEED A LANE: {need}
ALREADY DECIDED BY RULE (context only, do not answer): {decided}

The chapter of this design, for the facts:
{chapter}

Reply with only a JSON object, no other text:
{{"lanes": {{"<id>": "write" or "read", ...only the parts under NEED A LANE...}}, "notes": {{"<id>": "<note>", ...only the parts that get one...}}}}
"""


def prompt_for(folder, diagram, decided):
    net = diagram["network"]
    nodes, edges = net["nodes"], net.get("edges", [])
    parts = "\n".join(f"{n['id']} | {n['label']} | {n.get('kind')} | {n.get('hover', '(no text)')}" for n in nodes)
    lines = "\n".join(f"{e['from']} -> {e['to']}, {e.get('label', '(no label)')}{', async' if e.get('async') else ''}" for e in edges)
    need = [n["id"] for n in nodes if n.get("kind") in CALLERS and "lane" not in n and n["id"] not in decided]
    return PROMPT.format(max=NOTE_MAX, cap=max(2, len(nodes) // 5), parts=parts, lines=lines, flows=flows_of(folder), need=", ".join(need) or "(none)",
                         decided=", ".join(f"{i}={v}" for i, v in decided.items()) or "(none)", chapter=chapter_text(folder))


def claude_bin():
    found = os.environ.get("CLAUDE_BIN") or shutil.which("claude")
    if not found:
        raise SystemExit("no Claude Code CLI: put `claude` on the PATH or name the file in CLAUDE_BIN")
    return found


def ask(prompt):
    """The model's reply text. The CLI runs from an empty folder with no tools, on the subscription: the key is taken out of its environment."""
    env = {k: v for k, v in os.environ.items() if k != "ANTHROPIC_API_KEY"}
    with tempfile.TemporaryDirectory() as cwd:
        done = subprocess.run([claude_bin(), "-p", "--model", MODEL, "--output-format", "text", "--tools", ""], input=prompt, text=True,
                              capture_output=True, cwd=cwd, env=env, timeout=600)
    if done.returncode != 0:
        raise RuntimeError(f"the Claude Code CLI failed ({done.returncode}): {done.stderr.strip()[:300]}")
    return done.stdout


def parse(reply):
    match = re.search(r"\{.*\}", reply, re.S)
    if not match:
        raise ValueError("no JSON in the reply")
    out = json.loads(match.group(0))
    if not isinstance(out.get("lanes"), dict) or not isinstance(out.get("notes", {}), dict):
        raise ValueError("lanes and notes must be objects")
    return out


# ---------------------------------------------------------------- deciding

def plain_note(note, node, chapter, hover):
    """The note cleaned, or None when it breaks a rule."""
    if not isinstance(note, str):
        return None
    note = re.sub(r"\s+", " ", note).strip().rstrip(".")
    if not note or len(note) > NOTE_MAX or re.search(r"[:#{}\[\]\"'`|]|://|www\.", note):
        return None
    if note.lower() in node["label"].lower() or node["label"].lower() in note.lower():
        return None
    if any(d not in chapter and d not in (hover or "") for d in re.findall(r"\d[\d,.]*", note)):
        return None
    return note


def decide(folder, work):
    """{id: {lane?, note?}} for one question, from the rules and the model; the model's reply is kept in work."""
    diagram, _, _ = figure_of(folder)
    nodes, edges = diagram["network"]["nodes"], diagram["network"].get("edges", [])
    decided = {n["id"]: rule_lane(n, nodes, edges) for n in nodes if n.get("kind") in CALLERS and "lane" not in n}
    decided = {i: v for i, v in decided.items() if v}
    cache = work / f"{Path(folder).name}.json"
    if cache.is_file():
        reply = json.loads(cache.read_text())
    else:
        prompt = prompt_for(folder, diagram, decided)
        last = None
        for _ in range(2):
            try:
                reply = parse(ask(prompt))
                break
            except (ValueError, json.JSONDecodeError) as e:
                last = e
        else:
            raise RuntimeError(f"no usable reply: {last}")
        cache.write_text(json.dumps(reply, indent=1))
    chapter = chapter_text(folder)
    out = {}
    for n in nodes:
        entry = {}
        if n.get("kind") in CALLERS and "lane" not in n:
            lane = decided.get(n["id"]) or reply["lanes"].get(n["id"])
            if lane not in ("write", "read"):
                raise RuntimeError(f"no lane for {n['id']}")
            entry["lane"] = lane
        if "note" not in n:
            note = plain_note(reply.get("notes", {}).get(n["id"]), n, chapter, n.get("hover"))
            if note:
                entry["note"] = note
        if entry:
            out[n["id"]] = entry
    return out


# ---------------------------------------------------------------- writing

def yaml_text(value):
    if re.fullmatch(r"[A-Za-z][A-Za-z0-9 \-]*", value) and value.lower() not in ("yes", "no", "true", "false", "null", "on", "off", "y", "n"):
        return value
    return "'" + value.replace("'", "''") + "'"


def edit(folder, additions):
    """The file's text with each addition put in on its node's line, right after `kind: …`."""
    _, start, end = figure_of(folder)
    path = Path(folder) / "figures.yaml"
    lines = path.read_text(encoding="utf-8").split("\n")
    for node_id, add in additions.items():
        pattern = re.compile(r"^(\s*- \{id: " + re.escape(node_id) + r"\b.*?\bkind: [A-Za-z]+)(?=[,}])")
        for i in range(start, end):
            m = pattern.match(lines[i])
            if m:
                extra = "".join(f", {k}: {yaml_text(add[k])}" for k in ("lane", "note") if k in add)
                lines[i] = m.group(1) + extra + lines[i][m.end():]
                break
        else:
            block_edit(lines, node_id, add, start, end)
    return "\n".join(lines)


def block_edit(lines, node_id, add, start, end):
    """A node written over several lines: its fields go on lines of their own, under its `kind:` line."""
    for i in range(start, end):
        m = re.match(r"^(\s*)- id: " + re.escape(node_id) + r"\s*$", lines[i])
        if not m:
            continue
        for j in range(i + 1, end):
            if re.match(r"^" + m.group(1) + r"- ", lines[j]) or not lines[j].startswith(m.group(1) + "  "):
                break
            k = re.match(r"^(\s+)kind: [A-Za-z]+\s*$", lines[j])
            if k:
                lines[j + 1:j + 1] = [f"{k.group(1)}{key}: {yaml_text(add[key])}" for key in ("lane", "note") if key in add]
                return
    raise RuntimeError(f"no node {node_id} to edit")


def check_edit(folder, text, additions):
    """The edited text must read as the old document plus the additions, nothing else changed."""
    before = yaml.safe_load((Path(folder) / "figures.yaml").read_text(encoding="utf-8"))
    after = yaml.safe_load(text)
    for fig in before["figures"]:
        if fig["id"] == "diagram":
            for n in fig["network"]["nodes"]:
                n.update(additions.get(n["id"], {}))
    if before != after:
        raise RuntimeError("the edit changed more than the nodes' lane and note")


# ---------------------------------------------------------------- main

def folders(args):
    if args.all:
        found = sorted(p.parent for p in QUESTIONS.glob("*/*/figures.yaml"))
    else:
        found = []
        for a in args.targets:
            p = Path(a)
            if not p.is_dir():
                p = next(iter(QUESTIONS.glob(f"*/{a}")), p)
            found.append(p)
    return [f for f in found if figure_of(f)]


def one(folder, work):
    additions = decide(folder, work)
    text = edit(folder, additions)
    check_edit(folder, text, additions)
    return additions, text


def main():
    ap = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    ap.add_argument("targets", nargs="*")
    ap.add_argument("--all", action="store_true")
    ap.add_argument("--write", action="store_true")
    ap.add_argument("--work", default=str(Path(tempfile.gettempdir()) / "opengrind-lanes"))
    ap.add_argument("--jobs", type=int, default=4)
    ap.add_argument("--rules-only", action="store_true", help="print how many lanes the rules decide, ask nobody")
    args = ap.parse_args()
    work = Path(args.work)
    work.mkdir(parents=True, exist_ok=True)
    found = folders(args)
    if args.rules_only:
        total = decided = 0
        for f in found:
            d, _, _ = figure_of(f)
            nodes, edges = d["network"]["nodes"], d["network"].get("edges", [])
            for n in nodes:
                if n.get("kind") in CALLERS:
                    total += 1
                    decided += rule_lane(n, nodes, edges) is not None
        print(f"{decided} of {total} lanes decided by the rules in {len(found)} questions")
        return 0
    lanes = notes = written = 0
    failed = []
    with concurrent.futures.ThreadPoolExecutor(args.jobs) as pool:
        futures = {pool.submit(one, f, work): f for f in found}
        for future in concurrent.futures.as_completed(futures):
            f = futures[future]
            try:
                additions, text = future.result()
            except (RuntimeError, subprocess.TimeoutExpired) as e:
                failed.append(f"{f.name}: {e}")
                if "the Claude Code CLI failed" in str(e):
                    pool.shutdown(wait=False, cancel_futures=True)   # a failed call stops the run: the answers so far are saved
                    break
                continue
            lanes += sum("lane" in a for a in additions.values())
            notes += sum("note" in a for a in additions.values())
            if additions and args.write:
                (f / "figures.yaml").write_text(text, encoding="utf-8")
                written += 1
            elif additions:
                print(f"{f.name}: " + "; ".join(f"{i} {' '.join(f'{k}={v}' for k, v in a.items())}" for i, a in additions.items()))
    print(f"{len(found)} questions: {lanes} lanes, {notes} notes" + (f", {written} files written" if args.write else " (not written)"))
    for line in failed:
        print("FAILED " + line, file=sys.stderr)
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
