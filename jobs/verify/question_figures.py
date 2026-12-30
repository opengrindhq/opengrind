"""A design question's figures.yaml: its figures written in figure format 1, read and checked.

formats/question-figures.schema.json fixes the file's shape and formats/question-figures.json the rules a schema can't say.

    written(folder)            whether the folder keeps its figures this way
    figures(folder)            the figures as the board reads them: stamped, given their values, and with a map of each class diagram
    table_values(folder, doc)  an SQL question's tables block run in sqlite: {name: rows, or one cell}, or {name: Refused} for one that fails
    problems(folder, context)  why the file would be refused, as sentences; [] when it passes

Nothing here names a question or a track: what a figure is follows from its form, its style and its ids.
"""
import copy
import json
import re
import sqlite3
from pathlib import Path

import jsonschema
import yaml
from referencing import Registry, Resource

import figure_format as ff

ROOT = Path(__file__).resolve().parents[2]
F = ROOT / "formats"
FILE = "figures.yaml"
SCHEMA = json.loads((F / "question-figures.schema.json").read_text())
RULES = json.loads((F / "question-figures.json").read_text())
REGISTRY = Registry().with_resources([
    ("opengrind/figure.schema.json", Resource.from_contents(ff.SCHEMA)),
    ("opengrind/question-figures.schema.json", Resource.from_contents(SCHEMA)),
])
CODING = ("dsa", "sql")         # tracks whose figures show data, not a system
DIAGRAM = "diagram"            # the whole system (question-figures.json ids.diagram)
QUESTION = "question"          # the question alone (question-figures.json ids.question)
CALLERS = ("service", "worker")   # the kinds of the whole system that say lane (question-figures.json lanes)
CLASSES = "classes"            # a Build question's class diagram, the growing map of one written as a story
MAP = "-map"                   # a class diagram's map, which the build adds (ids.map)
ROLES = ff.RULES["closed"]["role"]
LOADER = yaml.SafeLoader   # the strict reader: the C one takes flow mappings the pure one refuses (a "?" in a bare label)
INLINE_HINT = ("an unquoted ': ' or ', ' in a value; inside an inline {...} or [...] mapping quote any text that holds "
               "': ', ', ', '?', '#', '{' or '[' (write \"free? fits(small)?\" in quotes), and keep prose in block style")


def yaml_message(path, error):
    """A YAML parse error as one sentence that names the file and the line, with the two usual causes."""
    path = Path(path)
    mark = getattr(error, "problem_mark", None)
    context = getattr(error, "context_mark", None)
    line = mark.line + 1 if mark else None
    out = f"{path.name}" + (f" line {line}" if line else "") + f": {getattr(error, 'problem', None) or error}"
    if getattr(error, "context", None):
        out += f" ({error.context}" + (f", begun on line {context.line + 1}" if context else "") + ")"
    inline = "flow" in str(getattr(error, "context", "")) or "mapping values are not allowed" in str(getattr(error, "problem", ""))
    try:
        lines = path.read_text(encoding="utf-8").splitlines()
        if line and line <= len(lines):
            out += f"; that line reads: {lines[line - 1].strip()[:100]}"
            inline = inline or "{" in lines[line - 1]
    except OSError:
        pass
    return out + (f". Likely cause: {INLINE_HINT}" if inline else "")


def yaml_errors(path):
    """[] when the file reads, else one sentence naming its file and line. Nothing is raised."""
    path = Path(path)
    try:
        yaml.load(path.read_text(encoding="utf-8"), Loader=LOADER)
    except yaml.YAMLError as e:
        return [yaml_message(path, e)]
    return []


def schema_message(e, most=160):
    """Why a schema error fired, without printing the value that failed: a long list says how long, not what it holds."""
    value, rule, bound = e.instance, e.validator, e.validator_value
    sized = ""
    if isinstance(value, (list, dict, str)):
        sized = f"{len(value)} {'items' if isinstance(value, list) else 'characters' if isinstance(value, str) else 'entries'}"
    if rule in ("maxItems", "maxLength", "maxProperties"):
        return f"holds {sized}; at most {bound} are allowed"
    if rule in ("minItems", "minLength", "minProperties"):
        return f"holds {sized}; at least {bound} are needed"
    if rule == "uniqueItems":
        return "holds the same item twice"
    message = e.message
    if isinstance(value, (list, dict)) or isinstance(value, str) and len(value) > 40:
        message = message.replace(repr(value), f"<{sized}>").replace(json.dumps(value), f"<{sized}>")
    return message[:most]


def _read(folder):
    """(document, error sentence): the file's mapping, else None; the error is set only when the file would not parse."""
    path = Path(folder) / FILE
    if not path.exists():
        return None, None
    try:
        doc = yaml.load(path.read_text(encoding="utf-8"), Loader=LOADER)
    except yaml.YAMLError as e:
        return None, yaml_message(path, e)
    return (doc if isinstance(doc, dict) else None), None


def _doc(folder):
    return _read(folder)[0]


def written(folder):
    """A figures.yaml that is a mapping, or one that would not parse: this format. DSA's older figures.yaml is a list."""
    doc, error = _read(folder)
    return doc is not None or error is not None


def body(fig):
    return fig.get(fig.get("form"), {})


def groups_of(fig):
    """A figure's reveal groups; a scene's are its members', in the order written (formats/question-figures.schema.json writtenScene)."""
    return fig.get("reveal") or [g for m in fig.get("figures") or [] for g in m.get("reveal") or []]


def given_refs(node):
    """Every {{given...}} placeholder a figure's texts hold, read by the figure format's own grammar: (steps, text), the steps
    being ff.STEP's, so that given, the name, then each index, key or field follow."""
    for _, text in ff.strings(node):
        for ref in ff.refs(text):
            if ref.startswith("given."):
                yield re.findall(ff.STEP, ref), ref


def _uses(node):
    """The given names a figure's texts, addresses and formulas name."""
    found = {steps[1] for steps, _ in given_refs(node) if len(steps) > 1}
    from system_design import BUILTINS, FUNCTIONS   # here, since system_design reads this module
    for entry in (node.get("data") or {}).get("derive", []) if isinstance(node, dict) else []:
        found |= set(re.findall(r"[A-Za-z_][A-Za-z0-9_]*", entry["formula"])) - set(BUILTINS) - set(FUNCTIONS)
    return found


JOB_WORDS = ("front", "logic", "data", "rule")   # figure.json open.nodeKind: a class's job
CONTRACTS = ("interface", "abstract")
HOLDING = ("owns", "holds", "knows", "uses", None)


def _guessed_data(fig, node):
    """Whether the board guesses a class of this diagram is data (mac/board/src/engine/layout/look.js jobsOf): no job word
    written, neither a contract nor what implements one, not the one class that holds others and nothing holds, and
    fields with no method."""
    nodes = fig["network"]["nodes"]
    edges = fig["network"].get("edges") or []
    if node.get("kind") in JOB_WORDS or node.get("kind") in CONTRACTS:
        return False
    kinds = {n["id"]: n.get("kind") for n in nodes}
    if any(e["from"] == node["id"] and e.get("kind") == "implements" and kinds.get(e["to"]) in CONTRACTS for e in edges):
        return False
    held = {e["to"] for e in edges if e["from"] != e["to"] and e.get("kind") in HOLDING}
    holders = {e["from"] for e in edges if e["from"] != e["to"] and e.get("kind") in HOLDING}
    extenders = {e["from"] for e in edges if e.get("kind") in ("implements", "extends")}
    roots = [n["id"] for n in nodes if n["id"] not in held and n["id"] not in extenders and n["id"] in holders and n.get("kind") not in CONTRACTS]
    if roots == [node["id"]]:
        return False
    texts = [line["text"] for c in node.get("compartments") or [] for line in c.get("lines") or [] if isinstance(line.get("text"), str)]
    return bool(texts) and not any("(" in t for t in texts)


def _map(fig):
    """A class diagram's map (ids.map): its classes, relations and groups, without members. A group that adds no part and no given
    value goes: one that changes a class's note through given stays, so the map changes at a step that only adds members."""
    out = copy.deepcopy(fig)
    out["id"] = (fig["id"][:32 - len(MAP)].rstrip("-") + MAP)
    out["title"] = f"{fig['title']}, without members"[:60]
    out.pop("caption", None)
    for node in out["network"]["nodes"]:
        if _guessed_data(fig, node):
            node["kind"] = "data"   # the board guesses data from members, which the map has none of
        node.pop("compartments", None)
    named = {x.get("reveal") for x in out["network"]["nodes"] + out["network"].get("edges", [])}
    first = out["reveal"][0]["id"]
    out["reveal"] = [g for g in out["reveal"] if g["id"] == first or g["id"] in named or _changes(out, g)]
    return out


def _dataset(folder, name):
    """The INSERT statements of one dataset of an SQL question's tests/datasets.yaml, or None."""
    path = Path(folder) / "tests/datasets.yaml"
    sets = yaml.safe_load(path.read_text()) if path.exists() else []
    return next((d["sql"] for d in sets or [] if d.get("id") == name), None)


class Refused(str):
    """Why a query of a tables block gave nothing: kept apart from a cell that is itself a word."""


def table_values(folder, doc):
    """An SQL question's tables block (formats/question-figures.json tables): each query run on its dataset over schema.sql, by
    sqlite, as {name: rows}, a row being a list of its cells (NULL is the word NULL, so a table shows it). A query that can't run gives its error sentence in
    place of rows, under the same name, so problems() says why and figures() leaves it out. A query marked value gives its one
    cell instead of rows, for a sentence that names a row's value. {} with no block."""
    block = (doc or {}).get("tables")
    if not block:
        return {}
    folder = Path(folder)
    schema = (folder / "schema.sql").read_text() if (folder / "schema.sql").exists() else None
    out = {}
    for name, query in (block.get("queries") or {}).items():
        sql, dataset = (query, block.get("dataset")) if isinstance(query, str) else (query.get("sql"), query.get("dataset", block.get("dataset")))
        one = isinstance(query, dict) and query.get("value")
        rows = _dataset(folder, dataset)
        if schema is None:
            out[name] = Refused("the question has no schema.sql, so tables has nothing to run on")
            continue
        if rows is None:
            out[name] = Refused(f"names dataset {dataset}, which tests/datasets.yaml does not hold")
            continue
        conn = sqlite3.connect(":memory:")
        try:
            conn.executescript(schema)
            conn.executescript(rows)
            conn.execute("PRAGMA query_only = ON")
            got = [["NULL" if v is None else v for v in r] for r in conn.execute(sql).fetchall()]
            if one and (len(got) != 1 or len(got[0]) != 1):
                out[name] = Refused(f"is marked value but gives {len(got)} rows of {len(got[0]) if got else 0} cells on {dataset}, not one cell")
            else:
                out[name] = got[0][0] if one else got
        except sqlite3.Error as e:
            out[name] = Refused(f"does not run on {dataset}: {e}")
        finally:
            conn.close()
    return out


def table_problems(folder, doc, tables):
    """Why an SQL question's tables block would be refused (formats/question-figures.json tables)."""
    block = doc.get("tables")
    if not block:
        return []
    out = []
    if not (Path(folder) / "schema.sql").exists():
        return [f"{FILE} tables: only an SQL question, which has schema.sql, runs queries"]
    for name in sorted(set(tables) & set(doc.get("given") or {})):
        out.append(f"{FILE} tables.queries.{name}: given has a value of the same name; a name is chosen or computed, not both")
    for name, got in tables.items():
        if isinstance(got, Refused):
            out.append(f"{FILE} tables.queries.{name}: {got}")
        elif isinstance(got, list) and not got:
            out.append(f"{FILE} tables.queries.{name}: returns no rows, so there is nothing to draw")
    for name, query in (block.get("queries") or {}).items():
        sql = query if isinstance(query, str) else query.get("sql", "")
        if not re.match(r"\s*(select|with)\b", sql, re.I) or ";" in sql.strip().rstrip(";"):
            out.append(f"{FILE} tables.queries.{name}: a query is one SELECT or WITH … SELECT")
    answer = block.get("answer")
    if answer:
        query = block["queries"].get(answer)
        dataset = query.get("dataset", block.get("dataset")) if isinstance(query, dict) else block.get("dataset")
        expected_path = Path(folder) / "tests/expected.json"
        expected = json.loads(expected_path.read_text()).get(dataset) if expected_path.exists() else None
        got = tables.get(answer)
        if query is None:
            out.append(f"{FILE} tables.answer: {answer} is not a query of tables")
        elif isinstance(query, dict) and query.get("value"):
            out.append(f"{FILE} tables.answer: {answer} gives one value, not the answer's rows")
        elif expected is None:
            out.append(f"{FILE} tables.answer: tests/expected.json holds no table for {dataset}")
        elif isinstance(got, list) and sorted(map(json.dumps, got)) != sorted(json.dumps(["NULL" if v is None else v for v in r]) for r in expected["rows"]):
            out.append(f"{FILE} tables.answer: {answer} returns rows other than the reference's on {dataset}, so the pictures and the "
                       f"answer disagree")
    return out


def _changes(fig, group):
    """Whether the group gives a value that a part of the figure shows."""
    return bool(set(group.get("given") or {}) & _uses(fig["network"]))


def figures(folder):
    """The file's figures as the board reads them: format and made stamped, data.given holding the file's values each names,
    the rows of an SQL question's tables block among them, and after each class diagram its map. [] when the folder has no such
    file."""
    doc = _doc(folder)
    if doc is None:
        return []
    given = {**(doc.get("given") or {}), **{n: v for n, v in table_values(folder, doc).items() if not isinstance(v, Refused)}}
    out = []
    for raw in doc.get("figures") or []:
        fig = {"format": ff.FORMAT, **copy.deepcopy(raw), "made": "writer"}
        names = sorted(n for n in _uses(raw) if n in given)
        if names:
            fig["data"] = {"given": {n: given[n] for n in names}, **fig.get("data", {})}
        out.append(fig)
        if fig.get("form") == "network" and body(fig).get("style") == "classes":
            out.append(_map(fig))
    return out


# ---------------------------------------------------------------- checks

def _nodes(fig):
    b = body(fig)
    return b.get("nodes") or b.get("actors") or []


def _diagram_edges(figs):
    diagram = next((f for f in figs if f["id"] == DIAGRAM), None)
    if diagram is None:
        return None
    return {frozenset((e["from"], e["to"])) for e in body(diagram).get("edges", [])}


def is_flow(fig):
    """A numbered sequence whose every message has a detail (ids.flow)."""
    seq = fig.get("sequence") or {}
    return fig.get("form") == "sequence" and seq.get("numbered") is True and all(m.get("detail") for m in seq.get("messages", []))


def build_context(b):
    """What a Build question's figures are checked against: its stages in order, and the methods each stage adds."""
    adds = {}
    for m in (b.get("signature") or {}).get("methods") or []:
        adds.setdefault(m.get("stage"), []).append(m["name"])
    return {"stages": [s["id"] for s in b["stages"]], "adds": adds}


def stage_problems(fig, context):
    """A Build class diagram's groups against build.yaml's stages (formats/question-figures.json roles.stages). Its first group
    is the design before any stage and names none. Each other group names a stage of build.yaml, the stages run in build.yaml's
    order, and no stage that adds members is left out. context: stages [ids in order], adds {stage: [methods it adds]}."""
    stages, adds = context.get("stages") or [], context.get("adds") or {}
    where, groups = f"{FILE} {fig['id']}", fig["reveal"]
    out = []
    if groups[0].get("stage") not in (None, stages[0]):
        out.append(f"{where} group {groups[0]['id']}: the first group of a class diagram is the design from the start, so it names no stage or the first stage of build.yaml ({stages[0]}), and it names {groups[0]['stage']}")
    named = []
    for g in groups[1:]:
        s = g.get("stage")
        if not s:
            out.append(f"{where} group {g['id']}: every group after the first of a class diagram names the stage of build.yaml that adds it")
        elif s not in stages:
            out.append(f"{where} group {g['id']}: stage {s} is no stage of build.yaml, which has {', '.join(stages)}")
        else:
            named.append(s)
    order = [stages.index(s) for s in named]
    if order != sorted(order):
        out.append(f"{where}: the groups name stages out of build.yaml's order; build.yaml runs {', '.join(stages)}, and the groups run {', '.join(named)}")
    for s in stages[1:]:
        if adds.get(s) and s not in named:
            out.append(f"{where}: no group names stage {s}, which adds {', '.join(adds[s][:3])} to the class; a class diagram has a group for each stage that adds members")
    return out


def problems(folder, context=None, track=None):
    """Why figures.yaml would be refused. context is figure_format's (estimates, stages, tests…); track is the question's."""
    folder = Path(folder)
    doc, error = _read(folder)
    if error:
        return [error]
    if doc is None:
        return [f"{FILE} is not a mapping with format and figures (formats/question-figures.schema.json)"]
    errs = sorted(jsonschema.Draft202012Validator(SCHEMA, registry=REGISTRY).iter_errors(doc), key=lambda e: list(map(str, e.absolute_path)))
    out = []
    for e in errs[:8]:
        while e.context:
            e = max(e.context, key=lambda c: len(list(c.absolute_path)))
        out.append(f"{FILE} {'.'.join(map(str, e.absolute_path))}: {schema_message(e)}")
    if errs:
        return out
    raw = doc["figures"]
    ids = [f["id"] for f in raw]
    for fid in sorted({i for i in ids if ids.count(i) > 1}):
        out.append(f"{FILE}: two figures are named {fid}")
    for fid in ids:
        if fid.endswith(MAP):
            out.append(f"{FILE} {fid}: an id ending in {MAP} is a map the build makes (formats/question-figures.json ids.map)")
    builds = track == "lld"
    coding = track in CODING     # no whole system: a coding question's pictures are of its data
    has_diagram = DIAGRAM in ids
    if not builds and not coding and not has_diagram:
        out.append(f"{FILE}: a system design question has a figure {DIAGRAM}, the whole system")
    if has_diagram:
        d = raw[ids.index(DIAGRAM)]
        if d.get("form") != "network" or body(d).get("style") != "system":
            out.append(f"{FILE} {DIAGRAM}: the whole system is a network of style system")
        else:
            for n in _nodes(d):
                if n.get("kind") in CALLERS and "lane" not in n:
                    out.append(f"{FILE} {DIAGRAM}: {n['id']} is a {n['kind']} with no lane, write or read (formats/question-figures.json lanes)")
                elif n.get("kind") not in CALLERS and "lane" in n:
                    out.append(f"{FILE} {DIAGRAM}: {n['id']} is not a service or a worker, so it has no lane (formats/question-figures.json lanes)")
    edges = _diagram_edges(raw)
    for fig in raw:
        where = f"{FILE} {fig['id']}"
        groups = groups_of(fig)
        roles = [g["role"] for g in groups]
        if roles != sorted(roles, key=ROLES.index):
            out.append(f"{where}: its groups run {', '.join(roles)}; they run example, then setup, then answer")
        if "example" in roles and "figures" not in fig and (fig.get("data") or {}).get("run"):
            to = "setup" if fig["id"] == QUESTION or set(roles) != {"example"} else "answer"
            out.append(f"{where}: role example, on a picture that replays a run. An interview would offer it and could never draw it. "
                       f"Write role: {to} (formats/question-figures.json roles.run)")
        if builds and fig.get("form") == "network" and body(fig).get("style") == "classes" and context and context.get("stages"):
            out.extend(stage_problems(fig, context))
        if len(groups) > 1:
            for g in groups:
                if not g.get("label"):
                    out.append(f"{where} group {g['id']}: a figure of two groups or more labels each with what it adds")
        if fig.get("form") == "sequence" and any(a.get("of") == DIAGRAM for a in _nodes(fig)) and is_flow(fig):
            for a in _nodes(fig):
                if a.get("of") != DIAGRAM:
                    out.append(f"{where}: actor {a['id']} of a flow is not a node of {DIAGRAM}")
        if edges is not None and fig["id"] != DIAGRAM:
            of = {n["id"]: n.get("of") == DIAGRAM for n in _nodes(fig)}
            lines = body(fig).get("messages") or body(fig).get("edges") or []
            for line in lines:
                a, b = line["from"], line.get("to") or line["from"]
                if a != b and of.get(a) and of.get(b) and frozenset((a, b)) not in edges:
                    out.append(f"{where}: {a} to {b} runs along no edge of {DIAGRAM}")
    if not builds and not coding and has_diagram and not any(is_flow(f) for f in raw):
        out.append(f"{FILE}: no flow: a numbered sequence over {DIAGRAM} with a detail on every message")
    tables = table_values(folder, doc)
    out.extend(table_problems(folder, doc, tables))
    given = {**(doc.get("given") or {}), **tables}
    used = set().union(*(_uses(f) for f in raw)) if raw else set()
    for name in sorted(set(given) - used):
        out.append(f"{FILE} given.{name}: no figure shows it")
    formulas = {e["name"] for f in raw for e in (f.get("data") or {}).get("derive", [])}
    for name in sorted(used - set(given) - formulas):
        out.append(f"{FILE}: {{{{given.{name}}}}} names no value of given")
    for fig in raw:
        for steps, ref in given_refs(fig):
            # A list's place, a map's key and so on down, read by the figure format's own path reader. A place that a run or an
            # item picks ($ or a variable in brackets) can't be known here.
            if len(steps) > 2 and steps[1] in given and not any(st.startswith("$") or st.startswith("[.") or re.fullmatch(r"\[[A-Za-z_]\w*\]", st) for st in steps[2:]):
                try:
                    ff.plain_read(given, steps[1:])
                except KeyError:
                    out.append(f"{FILE} {fig['id']}: {{{{{ref}}}}} leads nowhere in given: {steps[1]} has no such place")
    built = figures(folder)
    ctx = dict(context or {})
    ctx["figures"] = [f["id"] for f in built]
    for fig in built:
        for code, at, message in ff.problems(fig, ctx, "lesson"):
            out.append(f"{FILE} {fig['id']}{'.' + at if at else ''}: {code}: {message}")
    return out


def refs_problems(dossier, folder, where="dossier.yaml"):
    """Every figure the dossier names is one of the file's, and a group named is one of its groups (where.dossier). On a
    clarification only example groups go up, since an interviewer may show nothing else (interview.rule)."""
    figs = {f["id"]: f for f in figures(folder)}
    out = []

    def check(ref, at, examples_only=False):
        fid, _, group = ref.partition(":")
        fig = figs.get(fid)
        if fig is None:
            out.append(f"{where} {at}: {fid} is not a figure of {FILE}")
            return
        groups = {g["id"]: g.get("role") for g in fig.get("reveal", [])}
        if group and group not in groups:
            out.append(f"{where} {at}: {fid} has no group {group}")
        if examples_only:
            shown = [groups[group]] if group else [next(iter(groups.values()), "answer")]
            if shown != ["example"]:
                out.append(f"{where} {at}: {ref} is not an example group, and an interviewer may put up nothing else")

    for i, c in enumerate(dossier.get("clarifications") or []):
        for ref in c.get("figures") or []:
            check(ref, f"clarifications[{i}]", examples_only=True)
    for key in ("wrongApproaches", "deepDives", "followUps"):
        for i, item in enumerate(dossier.get(key) or []):
            for ref in item.get("figures") or []:
                check(ref, f"{key}[{i}]")
    for i, step in enumerate((dossier.get("teaching") or {}).get("lesson") or []):
        for ref in step.get("figures") or []:
            check(ref, f"teaching.lesson[{i}]")
    return out


PART_TEXT = ("label", "text", "sub", "then", "note", "detail", "value", "hover", "badge", "ref", "key", "lead", "many", "edge", "name", "title")


def placed(fig, by_id=None):
    """Every text a figure shows, with the group it first shows in: [(group index, where, text)]. Placement follows
    formats/figure.json reveal.order and reveal.hangs, as the engine's resolve.js does: a part is in its own group, else the
    group of what holds it (a cell its strip, a line its compartment, a compartment its node), else the first; and never before
    what it hangs on: an edge comes with the later of its two ends, a message with the later of its actors, a line with its
    node, a cell with its strip, a mark with its target. A grid's rows and cells are in its second group when it has two or
    more, its headings in its first. A node or actor with `of` shows the label it takes from that node of another figure, in
    the group where the node itself shows. Titles and group labels are not here: the sheet gives them to the voice from the
    start (see always)."""
    by_id = by_id or {}
    groups = [g["id"] for g in fig.get("reveal", [])]
    index = {g: i for i, g in enumerate(groups)}
    out, keys = [], {}

    def grp(reveal, fallback=0):
        return index.get(reveal, fallback) if reveal else fallback

    def add(key, group, hangs, item, at, extra=()):
        g = max([group] + [keys.get(k, 0) for k in hangs])
        if key is not None:
            keys[key] = g
        for k in PART_TEXT:
            if isinstance(item.get(k), str):
                out.append((g, at, item[k]))
        for k in ("cells", "columns"):   # a line's own cells, a compartment's headings
            if isinstance(item.get(k), list):
                out.extend((g, at, c) for c in item[k] if isinstance(c, str))
        out.extend((g, at, t) for t in extra if t)
        return g

    def taken(node, at):
        """The label a node or actor with `of` takes from the same node of another figure."""
        if "of" in node and "label" not in node:
            other = by_id.get(node["of"], {}).get("network", {})
            found = next((n for n in other.get("nodes", []) if n["id"] == node["id"]), None)
            if found and isinstance(found.get("label"), str):
                return [found["label"]]
        return []

    b, form = body(fig), fig.get("form")
    if form == "row":
        for s, strip in enumerate(b.get("strips", [])):
            sg = grp(strip.get("reveal"))
            sk = strip.get("id") or f"strip{s}"
            add(sk, sg, [], {"label": strip.get("label")}, f"strip {strip.get('id', s)}")
            for i, cell in enumerate(strip.get("cells", [])):
                add(cell.get("id") or f"{sk}.{i}", grp(cell.get("reveal"), sg), [sk], cell, f"cell {i} of strip {strip.get('id', s)}")
    elif form == "grid":
        rows = grp(groups[1]) if len(groups) >= 2 else 0
        for c, text in enumerate(b.get("columns", [])):
            out.append((0, f"column {c}", text))
        for r, row in enumerate(b.get("cells", [])):
            if r < len(b.get("rows", [])):
                out.append((rows, f"row {r}", b["rows"][r]))
            out.extend((rows, f"row {r}", t) for t in row if isinstance(t, str))
    elif form == "chart":
        for kind, part in (("series", "points"), ("bands", "spans")):
            for s in b.get(kind, []):
                sg = grp(s.get("reveal"))
                add(s.get("id"), sg, [], {"label": s.get("label")}, f"{kind[:-1]} {s.get('id')}")
                for i, p in enumerate(s.get(part, [])):
                    add(None, grp(p.get("reveal"), sg), [s.get("id")], p, f"{part[:-1]} {i} of {s.get('id')}")
    elif form == "tree":
        for n in b.get("nodes", []):
            add(n["id"], grp(n.get("reveal")), [n["parent"]] if n.get("parent") else [], n, f"node {n['id']}")
    elif form == "network":
        for n in b.get("nodes", []):
            ng = grp(n.get("reveal"))
            add(n["id"], ng, [], n, f"node {n['id']}", taken(n, n["id"]))
            for c, comp in enumerate(n.get("compartments", [])):
                ck = comp.get("id") or f"{n['id']}#{c}"
                cg = grp(comp.get("reveal"), ng)
                add(ck, cg, [n["id"]], comp, f"{n['id']} {comp.get('title', c)}")
                for l, line in enumerate(comp.get("lines", [])):
                    add(None, grp(line.get("reveal"), cg), [ck], line, f"{n['id']} {comp.get('title', c)} line {l}")
        for e in b.get("edges", []):
            add(None, grp(e.get("reveal")), [e["from"], e["to"]], e, f"edge {e['from']} to {e['to']}")
        for g in b.get("groups", []):
            add(None, grp(g.get("reveal")), [], g, f"group {g['id']}")
    elif form == "sequence":
        for a in b.get("actors", []):
            add(a["id"], grp(a.get("reveal")), [], a, f"actor {a['id']}", taken(a, a["id"]))
        for f in b.get("frames", []):
            add(f["id"], 0, [], f, f"frame {f['id']}")
        for i, m in enumerate(b.get("messages", [])):
            add(m.get("id"), grp(m.get("reveal")), [m["from"], m.get("to", m["from"])], m, f"message {i + 1}")
    elif form == "picture":
        for i, item in enumerate(b.get("items", [])):
            add(item.get("id"), grp(item.get("reveal")), [], item, f"item {i}")
        for i, part in enumerate(b.get("sketch", {}).get("parts", [])):
            add(part.get("id"), grp(part.get("reveal")), [], part, f"sketch part {i}",
                [ff.sketch_words(s) for s in part.get("shapes", []) if s.startswith("text ")])
    elif form == "card":
        for kind in ("lines", "items"):
            for i, line in enumerate(b.get(kind, [])):
                add(line.get("id"), grp(line.get("reveal")), [], line, f"{kind[:-1]} {i}")
    for m, mark in enumerate(fig.get("marks", [])):
        # A mark comes with its target: the later group of its own and of any part its address names.
        named = [k for address in mark.get("at", []) + ([mark["to"]] if mark.get("to") else []) for k in re.split(r"[.>~:\[\]]+", address) if k in keys]
        add(None, grp(mark.get("reveal")), named, mark, f"mark {m}")
    return out


def waits(fig, i):
    """Whether group i of a figure waits for a stage: it names one. Everything in it, its label too, shows only when that
    stage's twist comes, and the twist is what introduces its words."""
    return bool(groups_of(fig)[i].get("stage"))


def always(fig):
    """The texts the sheet gives the voice from the start: the title, the menu line, and the label of every group that waits
    for no stage. A figure whose groups all name a stage waits whole, so none of it is here."""
    if all(waits(fig, i) for i in range(len(groups_of(fig)))):
        return []
    return [("title", fig["title"])] + ([("use", fig["use"])] if fig.get("use") else []) \
        + [(f"group {g['id']} label", g["label"]) for i, g in enumerate(groups_of(fig)) if g.get("label") and not waits(fig, i)]


def seen(text, fig):
    """A text as the viewer reads it: each {{given...}} placeholder is the value it reads, and any other placeholder (an
    estimate, a formula) a number, which holds no word. The placeholder's own name is never shown."""
    given = (fig.get("data") or {}).get("given", {})

    def value(match):
        steps = re.findall(ff.STEP, match.group(1))
        if steps[:1] == ["given"] and len(steps) > 1 and steps[1] in given:
            try:
                got = ff.plain_read(given, steps[1:])
            except KeyError:
                return " "
            return f" {got} " if isinstance(got, (str, int, float)) else " "
        return " "

    return ff.BRACES.sub(value, text)


def held_in(text, phrase):
    """Whether a held-back phrase stands in a text: whole words, case and the space or hyphen between words ignored
    (figure_format.key_of), the last word taken in its plural (-s, -es, -ies for -y)."""
    words = ff.key_of(phrase)
    if not words:
        return False
    last = words.rsplit(" ", 1)[-1]
    ends = [re.escape(last)] + [re.escape(last) + "e?s"] + ([re.escape(last[:-1]) + "ies"] if last.endswith("y") else [])
    pattern = re.escape(words[:len(words) - len(last)]) + "(?:" + "|".join(ends) + ")"
    return re.search(rf"(?<![^\W_]){pattern}(?![^\W_])", ff.key_of(text)) is not None


def dossier_problems(dossier, folder, where="dossier.yaml"):
    """What a dossier beside a figures.yaml must have: a lesson in place of visualScripts, each deep dive
    with its figures and a second push, safe words for held-back words only, and every figure it names in the file."""
    if _read(folder)[1]:
        return []   # figures.yaml would not parse and problems says so; every name here would only fail for that
    out = refs_problems(dossier, folder, where)
    teaching = dossier.get("teaching") or {}
    if teaching.get("visualScripts"):
        out.append(f"{where} teaching.visualScripts: the board can't carry them out; teaching.lesson names figures instead")
    if not teaching.get("lesson"):
        out.append(f"{where} teaching.lesson: the order the lesson takes, each step with its question, its goal and its figures")
    for i, d in enumerate(dossier.get("deepDives") or []):
        if not d.get("figures"):
            out.append(f"{where} deepDives[{i}]: name the figures that go up with it")
        if not d.get("push"):
            out.append(f"{where} deepDives[{i}]: a second push, for an answer that stays at the surface")
    spelt = {}
    for p in dossier.get("neverReveal") or []:
        spelt.setdefault(ff.key_of(p), p)   # 'Tiers' and 'tiers' are one phrase here
    held = list(spelt.values())
    # The sheet gives the voice every title, menu line and group label from the start. What is in a group shows with it, so a
    # part of an example or setup group may not hold a held-back phrase, wherever its place in the figure puts it (placed).
    # A group that names a stage waits for it, label and all, and a figure of such groups waits whole (waits, always). The
    # first group of a Build class diagram may name none (problems, stage_problems), so a stage can't hide the design's start.
    # An answer group is where a held-back phrase belongs: the learner has said it by the time the group goes up. So a held-back
    # class that is an actor, or any other part, of an answer group is allowed.
    figs = {f["id"]: f for f in figures(folder)}
    for fig in figs.values():
        if fig["id"].endswith(MAP):
            continue   # the build's map repeats the diagram's classes, which are checked there
        groups = groups_of(fig)
        texts = always(fig)
        for g, at, text in placed(fig, figs):
            if groups[g].get("role") in ("example", "setup") and not waits(fig, g):
                texts.append((f"group {groups[g]['id']}, {at}", text))
        for at, text in texts:
            for phrase in held:
                if held_in(seen(text, fig), phrase):
                    out.append(f"{FILE} {fig['id']} {at}: holds {phrase!r}, which neverReveal holds back, where the voice sees it before the answer")
    for i, s in enumerate(dossier.get("safeWords") or []):
        if s["for"].lower() not in [p.lower() for p in dossier.get("neverReveal") or []]:
            out.append(f"{where} safeWords[{i}]: {s['for']!r} is not a phrase of neverReveal")
        if any(held_in(s["say"], p) for p in held):
            out.append(f"{where} safeWords[{i}]: its words hold a phrase of neverReveal")
    return out


def older_words(html):
    """The older file's words in a chapter beside a figures.yaml (where.chapter)."""
    return [w for w in ("data-system", "data-flow") if w in html]
