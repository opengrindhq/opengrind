"""Checks the plain task and the technique every question carries.

    python plain.py [question-id ...] [--require]

Each question.yaml may hold `task` (what is given and what must be produced, with no story) and `technique` (the method that
solves it). With --require every question must have both; without it a question that lacks them is only counted, so the
check can run while the fields are being filled. For the fields that exist it checks the length, that no text names an outside
site, that the technique names one method and not "A or B", and that no two questions have the same task, since the same task
and the same method is a reworded repeat: run jobs/verify/repeat.py on the pair. With ids it reports only those questions,
still comparing their tasks with every other question's.
"""
import re, sys
from collections import defaultdict
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import system_design  # noqa: E402  (its OUTSIDE pattern: no text names an outside site)

ROOT = HERE.parents[1]
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
MAX_TASK_WORDS, MAX_TECHNIQUE_WORDS = 80, 18
MAX_TASK_CHARS, MAX_TECHNIQUE_CHARS = 500, 160
# An "or" inside one method is fine when it joins two sides of a single choice. Any other "or" names two methods, and a technique is one.
ONE_METHOD_OR = re.compile(r"\b(include or exclude|take or skip|take or leave|pick or skip|keep or drop|add or remove|push or pop|left or right|min or max|even or odd|odd or even|"
                           r"bitwise or|\bor of|\bor[- ](?:mask|states?|values?|accumulation|operations?)\b|over or states|open or close|true or false|row or column|rows or columns|up or down|before or after|zero or one|on or off)\b", re.I)


OPERATOR_CONTEXT = re.compile(r"\b(bit|bits|bitwise|mask|masks|subsets?|shift|shifts|clear|doubling|accumulat\w*|filter|condition|conditions|where|states?|running)\b", re.I)


def operators_removed(text):
    """A capital OR in a technique about bits or a filter is the operator, not a choice between methods. Any other "or", in any case, stays."""
    return re.sub(r"\bOR\b", " ", text) if OPERATOR_CONTEXT.search(text) else text


def questions(catalog=ROOT / "catalog"):
    for path in sorted((catalog / "questions").rglob("question.yaml")):
        yield path.parent.name, yaml.load(path.read_text(), Loader=LOADER)


def problems(items, require=False):
    out, tasks = [], defaultdict(list)
    have = 0
    for qid, q in items:
        task, technique = (q.get("task") or "").strip(), (q.get("technique") or "").strip()
        if not task and not technique:
            if require:
                out.append(f"{qid}: no task and no technique")
            continue
        have += 1
        if not task or not technique:
            out.append(f"{qid}: has {'a task but no technique' if task else 'a technique but no task'}")
            continue
        if len(task) > MAX_TASK_CHARS:
            out.append(f"{qid}: task is {len(task)} characters (at most {MAX_TASK_CHARS})")
        if len(technique) > MAX_TECHNIQUE_CHARS:
            out.append(f"{qid}: technique is {len(technique)} characters (at most {MAX_TECHNIQUE_CHARS})")
        if len(task.split()) > MAX_TASK_WORDS:
            out.append(f"{qid}: task is {len(task.split())} words (at most {MAX_TASK_WORDS})")
        if len(technique.split()) > MAX_TECHNIQUE_WORDS:
            out.append(f"{qid}: technique is {len(technique.split())} words (at most {MAX_TECHNIQUE_WORDS})")
        # A story or a card has no solving method: its technique is the idea the answer rests on, which may weigh two things.
        if q.get("domain") not in ("behavioural", "fundamentals") and re.search(r"\bor\b", operators_removed(ONE_METHOD_OR.sub("", technique)), re.I):
            out.append(f"{qid}: technique names two methods: {technique!r}")
        for name, text in (("task", task), ("technique", technique)):
            if system_design.OUTSIDE.search(text):
                out.append(f"{qid}: {name} names an outside site")
            if re.search(r"https?:|www\.", text, re.I):
                out.append(f"{qid}: {name} has a link")
        tasks[re.sub(r"\W+", " ", task.lower()).strip()].append(qid)
    out += [f"same task: {', '.join(ids)}" for ids in tasks.values() if len(ids) > 1]
    return out, have


def main():
    items = list(questions())
    out, have = problems(items, "--require" in sys.argv)
    want = [a for a in sys.argv[1:] if not a.startswith("--")]
    if want:
        missing = sorted(set(want) - {qid for qid, _ in items})
        if missing:
            sys.exit(f"no question with the id {', '.join(missing)}")
        about = lambda p: p.split(": ", 1)[1].split(", ") if p.startswith("same task: ") else [p.split(":", 1)[0]]
        out = [p for p in out if set(about(p)) & set(want)]
        have = sum(1 for qid, q in items if qid in want and ((q.get("task") or "").strip() or (q.get("technique") or "").strip()))
        items = [(qid, q) for qid, q in items if qid in want]
    # The check proves itself: each case breaks exactly one rule and must produce that rule's message.
    ok = "Return the sum of the array's values."
    one = lambda **kw: [("a", {"task": ok, "technique": "prefix sums", **kw})]
    cases = [
        ("same task", [("a", {"task": ok, "technique": "prefix sums"}), ("b", {"task": ok, "technique": "a loop"})], "same task"),
        ("a task and no technique", [("a", {"task": ok})], "has a task but no technique"),
        ("a technique and no task", [("a", {"technique": "prefix sums"})], "has a technique but no task"),
        ("blank values are empty", [("a", {"task": "  ", "technique": ""})], None),
        ("two methods", one(technique="recursive OR iterative traversal"), "names two methods"),
        ("an outside address", one(task=ok + " See example.com for more."), "names an outside site"),
        ("a link", one(task=ok + " See http: here."), "has a link"),
        ("task words", one(task=" ".join(["word"] * 81)), "task is 81 words"),
        ("technique words", one(technique=" ".join(["word"] * 19)), "technique is 19 words"),
        ("task characters", one(task="w" * 501), "task is 501 characters"),
        ("technique characters", one(technique="w" * 161), "technique is 161 characters"),
    ]
    if problems([("a", {"task": ok, "technique": "a process owns memory or a thread shares it", "domain": "fundamentals"})], require=True)[0]:
        out.append("a card's technique was refused for weighing two things")
    for name, items_, message in cases:
        got = problems(items_, require=True)[0]
        if message is None:
            if got != ["a: no task and no technique"]:
                out.append(f"the check mishandled {name}: {got}")
        elif not any(message in g for g in got):
            out.append(f"the check passed a broken case: {name}")
    if problems(one(technique="include or exclude each element, then recurse"))[0]:
        out.append("the check refused one method with an 'or' inside it")
    print("\n".join(f"  FAIL {p}" for p in out) or f"plain forms ok: {have} of {len(items)} questions have them")
    return 1 if out else 0


if __name__ == "__main__":
    sys.exit(main())
