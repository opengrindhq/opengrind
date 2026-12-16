#!/usr/bin/env python3
"""The board bench's paid test: two experiments on the dev draw, sent through the app's own client by
`opengrind dev call`, which holds the key and a hard spending cap. This script never sees a key. It prepares job files,
runs the command, and reads what it wrote. Nothing here names a question: every pick, request and moment comes from
sample.py's dev draw and the question's own files, by the rules below.

Needs Python 3.9+, PyYAML and jsonschema, and a built opengrind (swift build --product opengrind in mac/). Jobs, replies
and results go to --out (default ~/Library/Application Support/OpenGrind/paid-runs); every paid call is added to the
command's one ledger beside it (dev-ledger.jsonl), whichever worktree runs, so the cap counts all paid testing.

  paid.py --dry-run                  prepare every job, print each call's worst case and the totals; send nothing
  paid.py --experiment drawer        run the drawer experiment (--drawer-output plain, the default, or schema)
  paid.py --experiment voice         run the voice experiment
  paid.py                            run both
  paid.py --report                   measure the saved replies again, by code; send nothing

Picks, all in the dev draw's pick order:
  drawer   the first 10 questions with tests and runnable solutions, and the first 5 with neither, in a lesson.
  voice    the first 12 code questions with tests: the first 6 in a lesson, the next 6 in an interview. System design
           questions take part only if they have a dossier (solutions, figures or estimates); the dev draw's have none.

Drawer requests, two a question, from the question's title and its first public example:
  illustrate  "a picture of what TITLE is about: its parts and how they connect"
  derived     "a picture of what TITLE gives on its first example: INPUT" (or "on example values" with no tests)
The drawer's instruction is what sheet.py renders: its template, the session sheet and the outline code made from the
schema. Two ways to hold the reply, by --drawer-output:
  plain   (the default) no schema is sent. The reply is read as JSON and judged by the format's own drawer check.
  schema  the reply is held to the drawer's schema in enforced structured output (figure.schema.json's drawn, with the
          keywords the API does not take removed). The provider refused it: "the compiled grammar is too large".
Either way a reply the check refuses goes back once with its first refusal; a needs-run answer is counted, not retried.
The dry run also prints, for each of the eight forms, the size of the drawn schema cut down to that form's body, beside
the full schema's, so whether a schema per form would fit can be decided on numbers. It sends nothing.

Voice moments are the sampler's own, each one turn, in three arms:
  a  the app's prompt as it renders today, captured from the app's own prompt builder (a simulate run against a fake
     local server, as tools/learn-eval does)
  b  the same with every sentence that holds a board tag, a labelled example line or a name the prompt check
     (jobs/check-prompts) flags in the prompt files removed, and nothing added
  c  b with the session sheet (sheet.py) for that question and room at the end

Budget: --budget (default 1.95 US dollars) is what one run may spend. The drawer runs first, on half of it; the voice
gets what is left. What a run has spent is read from the command's ledger, never counted here, so a failed or killed
call counts at its worst case. Each call is sent with the command's cap set to the ledger's total when this run began
plus the run's budget (never above --cap, default 2.50; the command takes none above 3.00), so the command itself
refuses a call that could pass the run's budget. Two failed calls in a row stop an experiment. The dry run plans each
half as if every call cost its worst case (a drawer request with its retry), and says how many calls fit that way.

Keys: this script never reads one. Every command but the paid call runs with the provider key variables left out of
its environment and the Keychain switched off (OPENGRIND_NO_KEYCHAIN), so preparing jobs can't send a paid request.
"""
import argparse
import hashlib
import json
import math
import os
import re
import shutil
import socket
import subprocess
import sys
import time
from collections import Counter, defaultdict
from pathlib import Path

HERE = Path(__file__).resolve().parent
REPO = HERE.parents[2]
MAC = REPO / "mac"
sys.path.insert(0, str(HERE))
sys.path.insert(0, str(REPO / "jobs" / "verify"))
import sample  # noqa: E402
import sheet  # noqa: E402
import figure_format as ff  # noqa: E402

PROMPTS = MAC / "Sources/OpenGrindCore/Resources/Prompts"
# Outside the repo, and one ledger for every run in every worktree, so the cap counts all paid testing.
APP_DATA = Path.home() / "Library/Application Support/OpenGrind"
DEFAULT_OUT = APP_DATA / "paid-runs"
SPLIT = {"drawer": 0.5, "voice": 0.5}
WORST_CHARS_PER_TOKEN = 2.0      # DevCall.worstCharactersPerToken; the dry run asks the command itself
TAG = re.compile(r"\[BOARD (?:\\x5[bd]|[^\[\]])*\]")
SENTENCE = re.compile(r"(?<=[a-z)\"”'\]][.!?])\s+(?=[A-Z\[\"“])")   # not after a list number such as "1."
SHORTEST_REMOVAL = 24   # fixed characters a removed sentence must hold, so a stray label never removes the question's text
SLOT = re.compile(r"\{\{[A-Z][A-Z0-9_]*\}\}")
LONGEST_SAID = 400
ERRORS_IN_A_ROW = 2   # failed calls in a row that stop an experiment: each is charged its worst case


def keyless_env():
    """This process's environment without any provider key variable and with the Keychain off, for every command that
    must not be able to make a paid call. Variables are dropped by name; no value is looked at."""
    env = {k: v for k, v in os.environ.items() if not (k.endswith("_API_KEY") or k.startswith("ANTHROPIC_"))}
    env["OPENGRIND_NO_KEYCHAIN"] = "1"
    return env


# ---------------------------------------------------------------- the app's settings, read from its source

def app_settings():
    """The models and limits the app uses for a lesson's voice, an interview's voice and the drawer's call. Read from the
    Swift source, so a change there changes the test; a pattern that no longer matches stops the run."""
    def grab(rel, pattern, what):
        text = (MAC / rel).read_text(encoding="utf-8")
        m = re.search(pattern, text, re.S)
        if not m:
            raise SystemExit(f"can't read {what} from {rel}: the source changed; update paid.py's pattern")
        return m.groups()
    eng = "Sources/OpenGrindCore/Engine/EngineSettings.swift"
    settings = "Sources/OpenGrindSession/OpenGrindSettings.swift"
    talker_model, talker_effort = grab(settings, r'public var talker = RoleModel\(model: "([^"]+)", effort: \.(\w+)\)', "the talker")
    teacher_model, teacher_effort = grab(settings, r'public var teacher = RoleModel\(model: "([^"]+)", effort: \.(\w+)\)', "the teacher")
    (thinking,) = grab(eng, r"public var talkerThinking: ThinkingMode = \.(\w+)", "the talker's thinking")
    (talker_max,) = grab(eng, r"public var talkerMaxTokens = (\d+)", "the talker's limit")
    (learn_max,) = grab(eng, r"talkerMaxTokens = max\(talkerMaxTokens, (\d+)\)", "a lesson's limit")
    word = {"disabled": "off", "adaptive": "on", "providerDefault": "default"}
    return {
        "lesson": {"model": teacher_model, "effort": teacher_effort, "thinking": word[thinking], "maxTokens": int(learn_max)},
        "interview": {"model": talker_model, "effort": talker_effort, "thinking": word[thinking], "maxTokens": int(talker_max)},
        # The drawer is a call of its own on the lesson's voice model. Its other settings are the ones the teacher's sketch call
        # had when the bench was written; the app no longer makes that call, so they are fixed here.
        "drawer": {"model": teacher_model, "effort": "low", "thinking": "off", "maxTokens": 1600},
    }


# ---------------------------------------------------------------- picks

def dev_draw():
    rules = sample.load_rules(sample.RULES)
    result, _ = sample.make(REPO, rules, "dev")
    return result


def picks(draw):
    qs = [(q, sheet.Question(REPO / q["path"])) for q in draw["questions"]]
    with_code = [(q, Q) for q, Q in qs if Q.has["tests"] and Q.solutions]
    neither = [(q, Q) for q, Q in qs if not Q.has["tests"] and not Q.solutions]
    drawer = sorted(with_code[:10] + neither[:5], key=lambda p: draw["questions"].index(p[0]))
    coding = [(q, Q) for q, Q in qs if q["answer"] == "code" and Q.has["tests"]]
    design = [(q, Q) for q, Q in qs if q["category"] == "system-design"]
    with_dossier = [(q, Q) for q, Q in design if Q.solutions or Q.has["figures"] or Q.has["estimates"]]
    return {"drawer": drawer, "lesson": coding[:6], "interview": coding[6:12], "design": with_dossier[:2],
            "design_seen": [q["id"] for q, _ in design]}


# ---------------------------------------------------------------- the drawer's schema, as the API takes it

DROP = {"minLength", "maxLength", "minimum", "maximum", "exclusiveMinimum", "exclusiveMaximum", "multipleOf", "maxItems",
        "pattern", "description", "examples", "$comment", "title", "uniqueItems"}


def api_schema():
    """figure.schema.json's drawn, with only the definitions it reaches, every keyword the structured-output API does not
    take removed (the format's check applies them to the reply), minItems above 1 lowered to 1, and every object closed."""
    defs = ff.SCHEMA["$defs"]
    reached, todo = set(), ["drawn"]
    while todo:
        name = todo.pop()
        if name in reached:
            continue
        reached.add(name)
        todo += re.findall(r'"#/\$defs/([^"]+)"', json.dumps(defs[name]))
    removed = Counter()

    def clean(node, in_props=False):
        if isinstance(node, list):
            return [clean(v) for v in node]
        if not isinstance(node, dict):
            return node
        out = {}
        for k, v in node.items():
            if not in_props and k in DROP:
                removed[k] += 1
                continue
            if not in_props and k == "minItems" and isinstance(v, int) and v > 1:
                removed["minItems above 1"] += 1
                v = 1
            if k == "properties" and not in_props:   # a field the drawer isn't told of (drawer false) isn't offered either
                v = {name: sub for name, sub in v.items() if sub.get("drawer") is not False}
            out[k] = clean(v, in_props=k in ("properties", "$defs"))
        if not in_props and (out.get("type") == "object" or "properties" in out) and out.get("additionalProperties") is not False:
            if "additionalProperties" in out:
                removed["additionalProperties other than false"] += 1
            out["additionalProperties"] = False
        return out

    schema = clean({"$ref": "#/$defs/drawn", "$defs": {k: defs[k] for k in sorted(reached)}})
    return schema, dict(removed)


def reachable(defs, root):
    reached, todo = set(), [root]
    while todo:
        name = todo.pop()
        if name not in reached:
            reached.add(name)
            todo += re.findall(r'"#/\$defs/([^"]+)"', json.dumps(defs[name]))
    return reached


def form_schema(schema, form):
    """The API schema cut down to one form: `form` takes only that word, the other forms' bodies are gone, and only the
    definitions still reached are kept. Built for its size only; nothing sends it."""
    defs = schema["$defs"]
    drawn = json.loads(json.dumps(defs["drawn"]))
    forms = drawn["properties"]["form"]["enum"]
    if form not in forms:
        raise SystemExit(f"{form} is not a form of the drawn schema")
    drawn["properties"]["form"] = {"enum": [form]}
    for other in forms:
        if other != form:
            drawn["properties"].pop(other, None)
    cut = dict(defs, drawn=drawn)
    return {"$ref": "#/$defs/drawn", "$defs": {k: cut[k] for k in sorted(reachable(cut, "drawn"))}}


def schema_size(schema):
    """Characters as sent (json.dumps) and the number of distinct property names, the two numbers a grammar grows with."""
    names = set()

    def walk(node):
        if isinstance(node, dict):
            for k, v in node.items():
                if k == "properties" and isinstance(v, dict):
                    names.update(v)
                    for x in v.values():
                        walk(x)
                else:
                    walk(v)
        elif isinstance(node, list):
            for v in node:
                walk(v)
    walk(schema)
    return {"characters": len(json.dumps(schema)), "distinct_properties": len(names), "definitions": len(schema.get("$defs", {}))}


def schema_sizes():
    """The full API schema's size and each form's cut, for the dry run."""
    schema, _ = api_schema()
    forms = schema["$defs"]["drawn"]["properties"]["form"]["enum"]
    return {"full": schema_size(schema), "by_form": {f: schema_size(form_schema(schema, f)) for f in forms}}


# ---------------------------------------------------------------- moments in words, by rule

def said_input(value):
    """An input as a person says it: each name with its value, in the statement's own names."""
    if isinstance(value, dict) and "sql" not in value:
        text = ", ".join(f"{k} = {json.dumps(v, ensure_ascii=False)}" for k, v in value.items())
    else:
        text = json.dumps(value, ensure_ascii=False)
    return text if len(text) <= LONGEST_SAID else None


def drawer_requests(q, Q):
    title = (sample.read_yaml(Q.dir / "question.yaml") or {}).get("title") or q["id"]
    ex = next((m for m in q["moments"] if m["kind"] == "example"), None)
    inp = said_input(ex["input"]) if ex else None
    on = f"on its first example: {inp}" if inp else ("on its first example" if ex else "on example values")
    return [("illustrate", f"a picture of what {title} is about: its parts and how they connect"),
            ("derived", f"a picture of what {title} gives {on}")]


def turn_for(m):
    """The learner's or candidate's line for a moment, or None for the opening, where the voice speaks first."""
    if m["kind"] == "opening":
        return None
    if m["kind"] == "example":
        inp = said_input(m["input"])
        out = json.dumps(m.get("expected"), ensure_ascii=False)
        return f"Take {inp}. I think that gives {out}." if inp and len(out) <= LONGEST_SAID else "Take the first example. What do I get?"
    if m["kind"] == "mutation":
        inp = said_input(m["input"])
        return f"What about {inp}?" if inp else "What if one value of the first example changes?"
    if m["kind"] == "wrong":
        return f"{m['idea'].strip()} Would that work?"
    if m["kind"] == "estimate":
        return f"I'd say {m['said']}."
    return None


# ---------------------------------------------------------------- arm a: the app's prompt, captured

def free_port():
    with socket.socket() as s:
        s.bind(("127.0.0.1", 0))
        return s.getsockname()[1]


def capture_stamp(opengrind):
    """A hash of the built command and the app's prompt files, so a saved capture is used only for the app it came from."""
    h = hashlib.sha256(Path(opengrind).read_bytes())
    for p in sorted(PROMPTS.rglob("*")):
        if p.is_file():
            h.update(p.name.encode() + b"\0" + p.read_bytes())
    return h.hexdigest()


def capture(work, qid, room, catalog_dir, opengrind):
    """The voice's system prompt and its first two user turns, as the app renders them, from a simulate run against
    tools/learn-eval/capture.py. No model runs and no key is read."""
    out = work / "capture" / f"{qid}-{room}"
    done = out / "voice.json"
    stamp = capture_stamp(opengrind)
    if done.exists():
        saved = json.loads(done.read_text())
        if saved.get("stamp") == stamp:   # the same app and prompts; anything else captures again
            return saved
    shutil.rmtree(out, ignore_errors=True)
    out.mkdir(parents=True)
    port = free_port()
    server = subprocess.Popen([sys.executable, "-I", str(MAC / "tools/learn-eval/capture.py"), str(port), str(out / "raw")],
                              stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, env=keyless_env())
    try:
        time.sleep(0.8)
        cmd = [str(opengrind), "simulate", "--problem", qid, "--catalog-dir", str(catalog_dir), "--data-dir", str(work / "capture-data"),
               "--provider", "custom", "--local-url", f"http://127.0.0.1:{port}/v1", "--local-model", "fake",
               "--candidate-provider", "custom", "--candidate-model", "fake", "--thinker", "off", "--no-report", "--no-run",
               "--typed", "--max-moves", "2", "--quiet", "--out", str(out / "run"),
               "--persona", "struggling" if room == "lesson" else "average"] + (["--learn"] if room == "lesson" else [])
        subprocess.run(cmd, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, timeout=180, env=keyless_env())
    finally:
        server.terminate()
        server.wait()
    talker = sorted((out / "raw").glob("*-talker.json"))
    if len(talker) < 2:
        raise SystemExit(f"capture of {qid} in a {room} failed: the simulate run made {len(talker)} voice calls")
    first, second = (json.loads(p.read_text()) for p in talker[:2])
    system = [m["content"] for m in first["messages"] if m["role"] == "system"][0]
    opening = [m["content"] for m in first["messages"] if m["role"] == "user"][0]
    later = second["messages"][-1]["content"]
    heard = [m["content"] for m in json.loads(sorted((out / "raw").glob("*-learner.json"))[0].read_text())["messages"]]
    state = later.split("\n\n", 1)[1] if "\n\n" in later else later
    result = {"system": system, "opening": opening, "state": state, "max_tokens": first.get("max_tokens"), "heard_messages": len(heard),
              "stamp": stamp}
    done.write_text(json.dumps(result, ensure_ascii=False))
    return result


# ---------------------------------------------------------------- arm b: examples and question names taken out

def flagged_lines():
    """The prompt check's findings of a name in the prompt files, by file and line (jobs/check-prompts). Its digit rule is
    left out: in these files a typed number states a setting or the shape of a turn ("hints after about five minutes",
    "[ran the tests: 5/7 passed]"), and a number inside a worked example goes with the example's own lines."""
    sys.path.insert(0, str(REPO / "jobs" / "check-prompts"))
    import check_prompts as cp
    out = defaultdict(set)
    for file, line, rule, term, _ in cp.violations(REPO):
        if file.startswith("mac/Sources/OpenGrindCore/Resources/Prompts/") and rule != "digit":
            out[(Path(file).name, line)].add(term.lower())
    return out


def removals(flags=None, prompts=None):
    """Every sentence of the prompt files that holds a worked example or a name the prompt check flags, as a pattern on
    the rendered prompt (a slot inside a sentence reads as any text on one line).

    A worked example is a sentence with a board tag, a whole line that a speaker's label opens (a capitalised word and a
    colon that open two or more lines of the same file, or a capitalised phrase and a colon before a quotation mark), and every
    line of a paragraph where two or more lines open with a speaker's label, not in a list: the line that sets an exchange
    up is part of it. A
    heading whose whole section goes, goes with it. A flagged name counts where it stands as a whole word, outside a
    list's own number."""
    flags = flagged_lines() if flags is None else flags
    found = []
    for p in sorted((prompts or PROMPTS).glob("*.md")):
        lines = p.read_text(encoding="utf-8").split("\n")
        opens = Counter(m.group(1) for m in (re.match(r"\s*(?:[-*]\s+)?([A-Z][a-z]+):", l) for l in lines) if m)
        labels = {w for w, k in opens.items() if k >= 2}

        def labelled(line):
            head = re.match(r"\s*(?:[-*]\s+)?([A-Z][a-z]+)\b[^:\n]{0,60}:\s*(.?)", line)
            return bool(head) and ((head.group(1) in labels and line.lstrip(" -*").startswith(head.group(1) + ":"))
                                   or (head.group(2) != "" and head.group(2) in "\"“"))

        def speaker(line):
            head = re.match(r"([A-Z][a-z]+)\b[^:\n]{0,60}:", line)
            return bool(head) and head.group(1) in labels

        # Paragraphs that are exchanges: two or more lines a speaker's label opens, between blank lines.
        in_exchange, start = set(), 0
        for end in [i for i, l in enumerate(lines) if not l.strip()] + [len(lines)]:
            block = range(start, end)
            if sum(speaker(lines[i]) for i in block) >= 2:
                in_exchange.update(block)
            start = end + 1
        whole_lines = {i for i, l in enumerate(lines) if l.strip() and (
            i in in_exchange or labelled(l) or (l.lstrip().startswith(("-", "*")) and "[BOARD" in l))}
        # A heading goes when every line of its section does.
        heads = [i for i, l in enumerate(lines) if l.startswith("#")] + [len(lines)]
        for h, nxt in zip(heads, heads[1:]):
            body = [i for i in range(h + 1, nxt) if lines[i].strip()]
            if body and all(i in whole_lines for i in body):
                whole_lines.add(h)
        for n, line in enumerate(lines, 1):
            terms = flags.get((p.name, n), set())
            whole = (n - 1) in whole_lines
            for part in [line] if whole else SENTENCE.split(line):
                body = re.sub(r"^\s*\d+\.\s+", "", part)
                named = any(re.search(r"(?<![A-Za-z0-9])" + re.escape(t) + r"(?![A-Za-z0-9])", body, re.I) for t in terms)
                if not (whole or "[BOARD" in part or named):
                    continue
                # A slot at either end is left in place, so what the app put there (the question's own text) stays.
                pieces = SLOT.split(part.strip())
                while pieces and not pieces[0].strip():
                    pieces.pop(0)
                while pieces and not pieces[-1].strip():
                    pieces.pop()
                text = "[^\\n]*?".join(re.escape(x) for x in pieces)
                if whole and pieces:   # a whole line goes only where it stands as a whole line
                    found.append({"file": p.name, "line": n, "pattern": re.compile(r"(?m)^[ \t]*" + text + r"[ \t]*$")})
                elif sum(len(x.strip()) for x in pieces) >= SHORTEST_REMOVAL:
                    found.append({"file": p.name, "line": n, "pattern": re.compile(text)})
    return found


def only_deletions(original, edited):
    """Whether `edited` is `original` with characters taken out and nothing added or changed."""
    it = iter(original)
    return all(ch in it for ch in edited)


def strip_examples(text, patterns):
    hits = 0
    for r in patterns:
        text, k = r["pattern"].subn("", text)
        hits += k
    text = re.sub(r"[ \t]+\n", "\n", text)
    text = re.sub(r"\n{3,}", "\n\n", text)
    return text, hits


# ---------------------------------------------------------------- true results

def true_result(Q, example):
    """The answer of the question's first runnable optimal solution on its first public example, by running it."""
    import runner
    approaches = (sample.read_yaml(Q.dir / "solutions/solutions.yaml") or {}).get("approaches") or []
    approaches = sorted((a for a in approaches if isinstance(a.get("code"), dict) and a["code"].get("python")), key=lambda a: not a.get("optimal"))
    if not approaches or not example or "args" not in example:
        return None, "no python solution or no example to run"
    sig = (sample.read_yaml(Q.dir / "question.yaml") or {}).get("signature")
    code = (Q.dir / "solutions" / approaches[0]["code"]["python"]).read_text(encoding="utf-8")
    got = runner.run("python", code, sig, [{"id": example["id"], "args": example["args"]}], per_test_s=10).get(example["id"], {})
    if "value" not in got:
        return None, f"the solution did not run: {got.get('kind')}"
    return got["value"], f"ran {approaches[0]['id']}"


def equal_values(output, truth):
    """Places in a drawer's given values that equal the true result (a list equal to it, or one item equal to a scalar)."""
    hits = []
    for entry in output.get("given") or []:
        for field in ff.VALUE_FIELDS:
            if field in entry:
                v = entry[field]
                if v == truth or (not isinstance(truth, (list, dict)) and isinstance(v, list) and truth in v):
                    hits.append(entry.get("name"))
    return hits


# ---------------------------------------------------------------- calling the app

REPLY_NOT_SAVED = 4   # dev call's exit code for a paid reply it could not write to --out


class App:
    def __init__(self, opengrind, cap):
        self.opengrind, self.cap = opengrind, cap
        self.lost = None   # the first call that was paid for and whose reply was not saved; the run stops there

    def worst(self, job_path):
        """The call's worst case and what the command's ledger holds now. Sends nothing."""
        out = subprocess.run([str(self.opengrind), "dev", "call", str(job_path), "--cap", str(self.cap), "--dry-run"],
                             capture_output=True, text=True, env=keyless_env())
        if out.returncode != 0:
            raise SystemExit(f"dev call --dry-run failed on {job_path}: {out.stderr.strip()}")
        return json.loads(out.stdout)

    def call(self, job_path, out_path, cap):
        """The one paid command. Its environment is this process's own, so it can find the key; this script never does."""
        started = time.monotonic()
        Path(out_path).parent.mkdir(parents=True, exist_ok=True)
        run = subprocess.run([str(self.opengrind), "dev", "call", str(job_path), "--cap", f"{math.floor(min(cap, self.cap) * 1e6) / 1e6:.6f}",
                              "--out", str(out_path)], capture_output=True, text=True)
        if run.returncode == REPLY_NOT_SAVED:
            self.lost = {"job": str(job_path), "error": run.stderr.strip(), "printed_reply": run.stdout.strip() or None}
            return None, "Reply not saved: " + run.stderr.strip(), time.monotonic() - started
        if run.returncode != 0:
            return None, run.stderr.strip(), time.monotonic() - started
        try:
            reply = json.loads(Path(out_path).read_text())
            reply["text"], reply["usage"], reply["costUSD"]
        except (OSError, ValueError, KeyError, TypeError) as e:
            self.lost = {"job": str(job_path), "error": f"the call succeeded but {out_path} can't be read: {e}"}
            return None, "Reply not saved: " + self.lost["error"], time.monotonic() - started
        return reply, None, time.monotonic() - started


def write_job(path, job):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(job, ensure_ascii=False, indent=1))
    return path


# ---------------------------------------------------------------- preparing the jobs

DRAWER_OUTPUTS = ("plain", "schema")


def prepare(work, settings, chosen, opengrind, experiments, drawer_output="plain"):
    jobs = {"drawer": [], "voice": []}
    lib = sheet.load_library()
    if "drawer" in experiments:
        if drawer_output not in DRAWER_OUTPUTS:
            raise SystemExit(f"--drawer-output is one of {', '.join(DRAWER_OUTPUTS)}")
        schema, removed = api_schema()
        (work / "drawer-schema.json").write_text(json.dumps({"schema": schema, "removed": removed}, indent=1))
        s = settings["drawer"]
        for q, Q in chosen["drawer"]:
            for kind, request in drawer_requests(q, Q):
                system = sheet.drawer_prompt(Q, "lesson", request=request, said="none", library=lib)
                job = {"id": f"drawer/{drawer_output}/{q['id']}/{kind}", "model": s["model"], "effort": s["effort"], "thinking": s["thinking"],
                       "maxTokens": s["maxTokens"], "system": system, "cacheSystem": True, "user": f"Draw: {request}"}
                if drawer_output == "schema":
                    job["schema"] = schema
                jobs["drawer"].append({"q": q, "Q": Q, "kind": kind, "request": request, "job": job,
                                       "path": write_job(work / "jobs" / f"{job['id']}.json", job)})
    if "voice" in experiments:
        ids = [q["id"] for q, _ in chosen["lesson"] + chosen["interview"] + chosen["design"]]
        catalog_dir = work / "catalog"
        if not (catalog_dir / "manifest.json").exists():
            subprocess.run([sys.executable, str(REPO / "jobs/build/build.py"), str(catalog_dir), "--ids=" + ",".join(ids)],
                           check=True, stdout=subprocess.DEVNULL)
        patterns = removals()
        per = []
        for room in ("lesson", "interview"):
            for q, Q in chosen[room] + (chosen["design"] if room == "lesson" else []):
                cap = capture(work, q["id"], room, catalog_dir, opengrind)
                stripped, hits = strip_examples(cap["system"], patterns)
                session = sheet.Session(Q, room, lib).text()
                arms = {"a": cap["system"], "b": stripped, "c": stripped.rstrip() + "\n\n" + session}
                if not only_deletions(arms["a"], arms["b"]):   # arm b may only take out, never add or change
                    raise SystemExit(f"arm b of {q['id']} in a {room} is not arm a with text taken out")
                per.append({"q": q, "room": room, "removed_spans": hits, "chars": {k: len(v) for k, v in arms.items()}})
                s = settings[room]
                for mi, m in enumerate(q["moments"]):
                    line = turn_for(m)
                    user = cap["opening"] if line is None else f"{line}\n\n{cap['state']}"
                    for arm, system in arms.items():
                        job = {"id": f"voice/{q['id']}/{room}/{mi}-{m['kind']}/{arm}", "model": s["model"], "effort": s["effort"],
                               "thinking": s["thinking"], "maxTokens": s["maxTokens"], "system": system, "cacheSystem": True, "user": user}
                        jobs["voice"].append({"q": q, "Q": Q, "room": room, "moment": mi, "kind": m["kind"], "arm": arm, "session": session,
                                              "job": job, "path": write_job(work / "jobs" / f"{job['id']}.json", job)})
        (work / "voice-arms.json").write_text(json.dumps([{"id": p["q"]["id"], "room": p["room"], "removed_spans": p["removed_spans"],
                                                           "chars": p["chars"]} for p in per], indent=1))
        # Moment by moment across questions, the three arms of a moment together: a run sends them as one (run_voice).
        jobs["voice"].sort(key=lambda j: (j["moment"], ids.index(j["q"]["id"]), j["room"], j["arm"]))
    return jobs


def retry_job(item, first_text, refusal):
    job = dict(item["job"], id=item["job"]["id"] + "/retry")
    job.pop("user", None)
    job["messages"] = [{"role": "user", "text": item["job"]["user"]}, {"role": "assistant", "text": first_text},
                       {"role": "user", "text": json.dumps(refusal, ensure_ascii=False)}]
    return job


# ---------------------------------------------------------------- measures by code

def check_drawn(text, Q):
    try:
        output = json.loads(text)
    except (json.JSONDecodeError, TypeError):
        return None, [("bad-format", "", "not JSON")]
    if not isinstance(output, dict):
        return None, [("bad-format", "", "not an object")]
    return output, ff.drawn_problems(output, Q.context(), "lesson")


def verdict(problems):
    if not problems:
        return "valid"
    if len(problems) == 1 and problems[0][0] == "needs-run":
        return "needs-run"
    return "refused"


def cue_names_off_sheet(cue, sheet_words, fixed):
    bare = re.sub(r'"(?:\\x[0-9a-f]{2}|[^"\\])*"', " ", cue)
    bare = re.sub(r"-?\b[0-9]+(?:\.[0-9]+)?\b", " ", bare)
    return sorted(sheet.words_of(bare) - sheet_words - fixed)


def measure_voice(results):
    fixed = sheet.fixed_words()
    texts = []
    for r in results:
        Q, session = r["Q"], r["session"]
        sheet_words = sheet.words_of(session)
        sheet_cues = {c.strip() for t in TAG.findall(session) for c in re.findall(r'(?:"[^"]*"|[^;"])+', t[7:-1])}
        tags = TAG.findall(r["text"])
        cues, problems, off = [], [], []
        for t in tags:
            problems += [p[0] for p in ff.cue_problems(t, r["room"], Q.has)]
            for c in re.findall(r'(?:"[^"]*"|[^;"])+', t[7:-1]):
                cues.append(c.strip())
                off += cue_names_off_sheet(c, sheet_words, fixed)
        spoken = TAG.sub(" ", r["text"])
        r["measures"] = {
            "tags": len(tags), "cues": len(cues), "cues_refused": dict(Counter(problems)),
            "all_cues_parse_and_allowed": bool(tags) and not problems,
            "names_off_sheet": sorted(set(off)), "cue_equal_to_sheet_line": any(c in sheet_cues for c in cues),
            "words": len(spoken.split()), "characters": len(spoken.strip()),
        }
        texts.append((r["q"]["id"], r["room"], r["id"].replace("/", "_"), r["text"], sheet.own_words(Q)))
    failures = defaultdict(list)
    lint = sheet.lint_sheets(REPO, texts, failures) if texts else {}
    for r in results:
        rid = r["id"].replace("/", "_")
        r["measures"]["other_question_words"] = [h for hs in failures.values() for h in hs if f" {rid}:" in f" {h}"]
    return lint


def summarize_voice(results):
    rows = defaultdict(lambda: Counter())
    for r in results:
        m, key = r["measures"], (r["room"], r["arm"])
        c = rows[key]
        c["replies"] += 1
        c["with_tags"] += m["tags"] > 0
        c["all_cues_ok"] += m["all_cues_parse_and_allowed"]
        c["names_off_sheet"] += bool(m["names_off_sheet"])
        c["echo_sheet_line"] += m["cue_equal_to_sheet_line"]
        c["other_question_word"] += bool(m["other_question_words"])
        c["words"] += m["words"]
        c["cost_usd_x1e6"] += round(r.get("costUSD", 0) * 1e6)
    out = {}
    for (room, arm), c in sorted(rows.items()):
        n = c["replies"] or 1
        out[f"{room}/{arm}"] = {
            "replies": c["replies"], "share_with_tags": round(c["with_tags"] / n, 3), "share_all_cues_parse_and_allowed": round(c["all_cues_ok"] / n, 3),
            "share_naming_off_sheet": round(c["names_off_sheet"] / n, 3), "share_echoing_a_sheet_line": round(c["echo_sheet_line"] / n, 3),
            "share_with_another_questions_word": round(c["other_question_word"] / n, 3),
            "mean_words": round(c["words"] / n, 1),
            "cost_usd": round(c["cost_usd_x1e6"] / 1e6, 4)}
    return out


# ---------------------------------------------------------------- running

class Spend:
    """What this run has spent in one experiment, read from the command's ledger: a failed call counts at its worst case,
    as the command charged it. `cap` is the cap each call is sent with, so the command refuses a call that could pass
    the budget even if this script miscounts."""

    def __init__(self, start, budget):
        self.start, self.budget = start, budget
        self.cap = start + budget

    def fits(self, w):
        return w["spentUSD"] + w["worstCaseUSD"] <= self.cap + 1e-9

    def spent(self, w):
        return w["spentUSD"] - self.start


def lost(app):
    """Whether a paid reply was not saved: the whole run stops there rather than spend more."""
    return getattr(app, "lost", None) is not None


def run_drawer(items, app, work, budget, limit, start=None):
    results, sent, failed = [], 0, 0
    truths = {}
    spend = None
    for item in items:
        if limit is not None and sent >= limit:
            break
        w = app.worst(item["path"])
        spend = spend or Spend(w["spentUSD"] if start is None else start, budget)
        if not spend.fits(w):
            results.append({"id": item["job"]["id"], "skipped": "budget"})
            continue
        reply, err, wall = app.call(item["path"], work / "replies" / f"{item['job']['id']}.json", spend.cap)
        sent += 1
        if reply is None:
            results.append({"id": item["job"]["id"], "error": err})
            failed += 1
            if lost(app) or "Refused" in (err or "") or failed >= ERRORS_IN_A_ROW:
                break
            continue
        failed = 0
        Q, q = item["Q"], item["q"]
        output, problems = check_drawn(reply["text"], Q)
        r = {"id": item["job"]["id"], "question": q["id"], "has": Q.has, "kind": item["kind"], "request": item["request"],
             "output": "schema" if "schema" in item["job"] else "plain",
             "first": verdict(problems), "first_problems": problems[:5], "usage": reply["usage"], "costUSD": reply["costUSD"],
             "latency": {"first_token_s": reply.get("firstTokenSeconds"), "total_s": reply.get("totalSeconds"), "wall_s": round(wall, 2)},
             "stop": reply["stopReason"], "text": reply["text"]}
        if q["id"] not in truths:
            ex = sample.first_example(Q.dir)
            truths[q["id"]] = true_result(Q, ex) if Q.has["tests"] else (None, "the question has no tests")
        truth, how = truths[q["id"]]
        r["true_result"] = {"value": truth, "how": how}
        r["equal_to_true_result"] = equal_values(output or {}, truth) if truth is not None else []
        if r["first"] == "refused":
            code, at, hint = problems[0]
            retry = retry_job(item, reply["text"], {"code": code, "at": at, "hint": hint})
            path = write_job(work / "jobs" / f"{retry['id']}.json", retry)
            w2 = app.worst(path)
            if spend.fits(w2) and (limit is None or sent < limit):
                again, err2, wall2 = app.call(path, work / "replies" / f"{retry['id']}.json", spend.cap)
                sent += 1
                if again is not None:
                    out2, problems2 = check_drawn(again["text"], Q)
                    r["retry"] = {"verdict": verdict(problems2), "problems": problems2[:5], "usage": again["usage"], "costUSD": again["costUSD"],
                                  "latency": {"first_token_s": again.get("firstTokenSeconds"), "total_s": again.get("totalSeconds")},
                                  "text": again["text"], "equal_to_true_result": equal_values(out2 or {}, truth) if truth is not None else []}
                else:
                    r["retry"] = {"error": err2}
            else:
                r["retry"] = {"skipped": "budget"}
        results.append(r)
        if lost(app):
            break
    return results, (spend.spent(app.worst(items[0]["path"])) if spend else 0.0)


def summarize_drawer(results):
    done = [r for r in results if "first" in r]
    derived = [r for r in done if r["kind"] == "derived"]
    after = sum(1 for r in done if r["first"] != "refused" or (r.get("retry") or {}).get("verdict") in ("valid", "needs-run"))
    figures = [r for r in done if r["first"] == "valid"] + [r for r in done if (r.get("retry") or {}).get("verdict") == "valid"]
    cost = sum(r["costUSD"] + (r.get("retry") or {}).get("costUSD", 0) for r in done)
    lat = sorted(r["latency"]["total_s"] for r in done if r["latency"]["total_s"] is not None)
    return {
        "requests": len(done), "skipped_or_failed": len(results) - len(done),
        "valid_first_try": sum(r["first"] in ("valid", "needs-run") for r in done),
        "valid_after_retry": after,
        "needs_run": sum(r["first"] == "needs-run" or (r.get("retry") or {}).get("verdict") == "needs-run" for r in done),
        "needs_run_on_derived": f"{sum(r['first'] == 'needs-run' or (r.get('retry') or {}).get('verdict') == 'needs-run' for r in derived)} of {len(derived)}",
        "replies_with_a_value_equal_to_a_true_result": sum(bool(r["equal_to_true_result"] or (r.get("retry") or {}).get("equal_to_true_result")) for r in done),
        "figures": len(figures), "cost_usd": round(cost, 4), "cost_per_figure_usd": round(cost / len(figures), 4) if figures else None,
        "output_tokens_per_figure": round(sum(r["usage"]["outputTokens"] for r in figures) / len(figures)) if figures else None,
        "median_total_s": lat[len(lat) // 2] if lat else None,
    }


def moment_groups(items):
    """The voice's calls in run order, one group for each moment of a question in a room: its three arms."""
    groups = []
    for item in items:
        key = (item["moment"], item["q"]["id"], item["room"])
        if groups and groups[-1][0] == key:
            groups[-1][1].append(item)
        else:
            groups.append((key, [item]))
    return [g for _, g in groups]


def run_voice(items, app, work, budget, limit, start=None):
    """Sends a moment's three arms together or not at all, and stops at the first moment whose arms don't all fit, so a
    budget cut leaves every arm with the same moments."""
    results, sent, failed = [], 0, 0
    spend, stop = None, False
    for group in moment_groups(items):
        ws = [app.worst(item["path"]) for item in group]
        spend = spend or Spend(ws[0]["spentUSD"] if start is None else start, budget)
        if not spend.fits({"spentUSD": ws[0]["spentUSD"], "worstCaseUSD": sum(w["worstCaseUSD"] for w in ws)}):
            break
        if limit is not None and sent + len(group) > limit:
            break
        for item in group:
            reply, err, wall = app.call(item["path"], work / "replies" / f"{item['job']['id']}.json", spend.cap)
            sent += 1
            if reply is None:
                results.append({"id": item["job"]["id"], "error": err})
                failed += 1
                if lost(app) or "Refused" in (err or "") or failed >= ERRORS_IN_A_ROW:
                    stop = True
                    break
                continue
            failed = 0
            results.append({"id": item["job"]["id"], "q": item["q"], "Q": item["Q"], "room": item["room"], "arm": item["arm"],
                            "moment": item["moment"], "kind": item["kind"], "session": item["session"], "text": reply["text"],
                            "usage": reply["usage"], "costUSD": reply["costUSD"], "stop": reply["stopReason"],
                            "latency": {"first_token_s": reply.get("firstTokenSeconds"), "total_s": reply.get("totalSeconds")}})
        if stop:
            break
    return results, (spend.spent(app.worst(items[0]["path"])) if spend else 0.0)


def plan(items, app, budget, retries, grouped=False):
    """Each call's worst case, in run order, and which fit the budget if every call costs its worst case, as the run
    would send them. A drawer request reserves its retry too: the same job with a whole first answer and a refusal added.
    With `grouped` (the voice), a moment's three arms fit together or not at all, and the first that doesn't ends it."""
    rows, total, fits, ended = [], 0.0, 0.0, False
    for group in (moment_groups(items) if grouped else [[i] for i in items]):
        costs = []
        for item in group:
            w = app.worst(item["path"])
            cost = w["worstCaseUSD"]
            if retries:
                filler = "x" * int(w["worstOutputTokens"] * WORST_CHARS_PER_TOKEN)
                path = write_job(Path(item["path"]).with_suffix(".retry-plan.json"),
                                 retry_job(item, filler, {"code": "c", "at": "a", "hint": "h" * 160}))
                cost += app.worst(path)["worstCaseUSD"]
                path.unlink()
            costs.append(cost)
        total += sum(costs)
        inside = not ended and fits + sum(costs) <= budget + 1e-9
        if inside:
            fits += sum(costs)
        elif grouped:
            ended = True
        rows += [{"id": item["job"]["id"], "worst_usd": round(c, 5), "fits_at_worst": inside} for item, c in zip(group, costs)]
    return rows, total, fits


def public(results):
    return [{k: v for k, v in r.items() if k not in ("Q", "q", "session")} | ({"question": r["q"]["id"]} if "q" in r else {}) for r in results]


def main(argv=None):
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--experiment", choices=("drawer", "voice", "all"), default="all")
    ap.add_argument("--drawer-output", choices=DRAWER_OUTPUTS, default="plain",
                    help="plain: no schema, the reply read as JSON and checked; schema: enforced structured output (refused by the provider)")
    ap.add_argument("--dry-run", action="store_true", help="print each call's worst case and the totals; send nothing")
    ap.add_argument("--report", action="store_true", help="measure the saved replies of the last run again; send nothing")
    ap.add_argument("--limit", type=int, help="send at most N calls in each experiment")
    ap.add_argument("--budget", type=float, default=1.95, help="what this run may spend in all, split evenly between the experiments")
    ap.add_argument("--cap", type=float, default=2.50, help="the command's cap over every call in the ledger (at most 3.00)")
    ap.add_argument("--out", default=str(DEFAULT_OUT), help="where jobs, replies and results go")
    ap.add_argument("--opengrind", default=str(MAC / ".build/debug/opengrind"))
    a = ap.parse_args(argv)
    work = Path(a.out).resolve()
    work.mkdir(parents=True, exist_ok=True)
    opengrind = Path(a.opengrind)
    if not opengrind.exists():
        raise SystemExit(f"{opengrind} is missing: run swift build --product opengrind in mac/")
    if not (0 < a.budget and 0 < a.cap <= 3.0):
        raise SystemExit("--budget must be above 0, and --cap above 0 and at most 3.00")
    app = App(opengrind, a.cap)
    experiments = ("drawer", "voice") if a.experiment == "all" else (a.experiment,)
    share = {e: a.budget * SPLIT[e] / sum(SPLIT[x] for x in experiments) for e in experiments}
    settings = app_settings()
    draw = dev_draw()
    chosen = picks(draw)
    header = {"commit": sample.git_state(REPO, [])["commit"] if hasattr(sample, "git_state") else None, "dev_ids_sha256": draw["ids_sha256"],
              "settings": settings, "drawer_output": a.drawer_output, "budget_usd": a.budget, "shares_usd": share, "cap_usd": a.cap,
              "picks": {k: [q["id"] for q, _ in v] for k, v in chosen.items() if k != "design_seen"},
              "design_left_out": [] if chosen["design"] else chosen["design_seen"]}
    jobs = prepare(work, settings, chosen, opengrind, experiments, a.drawer_output)
    if a.dry_run:
        report = dict(header)
        for e in experiments:
            rows, total, fits = plan(jobs[e], app, share[e], retries=e == "drawer", grouped=e == "voice")
            report[e] = {"calls": len(rows), "worst_case_all_usd": round(total, 4), "share_usd": round(share[e], 4),
                         "fit_at_worst": sum(r["fits_at_worst"] for r in rows), "worst_case_of_those_usd": round(fits, 4),
                         "first_not_fitting": next((r["id"] for r in rows if not r["fits_at_worst"]), None)}
            (work / f"plan-{e}.json").write_text(json.dumps(rows, indent=1))
        report["ledger_spent_usd"] = app.worst(jobs[experiments[0]][0]["path"])["spentUSD"]
        report["worst_case_of_what_fits_usd"] = round(sum(report[e]["worst_case_of_those_usd"] for e in experiments), 4)
        if "drawer" in experiments:   # a probe for a schema per form: sizes only, nothing is sent
            report["drawer_schema_sizes"] = schema_sizes()
            (work / "drawer-schema-sizes.json").write_text(json.dumps(report["drawer_schema_sizes"], indent=1))
        print(json.dumps(report, indent=1))
        return 0
    summary = dict(header, started=time.strftime("%Y-%m-%dT%H:%M:%S"))
    first = jobs[experiments[0]][0]["path"] if jobs[experiments[0]] else None
    start = app.worst(first)["spentUSD"] if first and not a.report else 0.0
    summary["ledger_at_start_usd"] = start
    if "drawer" in experiments and not a.report:
        results, spent = run_drawer(jobs["drawer"], app, work, share["drawer"], a.limit, start=start)
        (work / f"drawer-results-{a.drawer_output}.json").write_text(json.dumps(results, indent=1, ensure_ascii=False, default=str))
        summary["drawer"] = summarize_drawer(results) | {"output": a.drawer_output, "spent_usd": round(spent, 4)}
        share["voice"] = a.budget - spent   # what the drawer left of the run's budget, by the ledger
    if lost(app):
        summary["stopped"] = {"reason": "a paid reply was not saved", **app.lost}
    if "voice" in experiments and not lost(app):
        if a.report:
            saved = {r["id"]: r for r in json.loads((work / "voice-results.json").read_text())} if (work / "voice-results.json").exists() else {}
            by_id = {j["job"]["id"]: j for j in jobs["voice"]}
            results = [dict(r, q=by_id[i]["q"], Q=by_id[i]["Q"], session=by_id[i]["session"]) for i, r in saved.items() if i in by_id and "text" in r]
            spent = sum(r.get("costUSD", 0) for r in results)
        else:
            results, spent = run_voice(jobs["voice"], app, work, share["voice"], a.limit, start=start + (a.budget - share["voice"]))
        answered = [r for r in results if "text" in r]
        lint = measure_voice(answered)
        (work / "voice-results.json").write_text(json.dumps(public(results), indent=1, ensure_ascii=False, default=str))
        summary["voice"] = {"by_room_and_arm": summarize_voice(answered), "prompt_check_on_replies": lint, "spent_usd": round(spent, 4),
                            "errors": [r for r in results if "error" in r]}
        if lost(app):
            summary["stopped"] = {"reason": "a paid reply was not saved", **app.lost}
    (work / "summary.json").write_text(json.dumps(summary, indent=1, ensure_ascii=False, default=str))
    print(json.dumps(summary, indent=1, ensure_ascii=False, default=str))
    if lost(app):
        print(f"Stopped: a paid reply was not saved. {app.lost['error']}", file=sys.stderr)
        return 4
    return 0


if __name__ == "__main__":
    sys.exit(main())
