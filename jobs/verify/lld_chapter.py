"""A Build question's solution as a chapter. The build calls `build`, and the checker calls `problems`.

A chapter is `chapter.html` next to `build.yaml`: parts in a fixed order, each naming the formats it is for, with figures
named in it and described as data in the blueprint. The result is one run of parts for each format the question offers,
as finished HTML; a client adds only the stylesheet and which code language to show.

The diagram and the code in a chapter are read from the reference, so neither can drift from what passes the tests.
"""
import ast, re
from html import escape
from html.parser import HTMLParser

import sd_chapter
import sd_figures as figs
import written_figures as written

FORMATS = ("classic", "machine-coding", "implementation")
ALL, TALK = set(FORMATS), {"classic", "machine-coding"}
# (part, title, the formats it is for). The order is the order of every chapter, so a reader finds the same thing in the
# same place from one question to the next.
PARTS = (
    ("clarify", "Ask before you design", ALL),
    ("classes", "The classes and their jobs", ALL),
    ("diagram", "Class diagram", ALL),
    ("flows", "How a call moves through it", ALL),
    ("patterns", "Patterns, and the ones we skipped", TALK),
    ("choices", "The choices we made", ALL),
    ("concurrency", "When two calls race", TALK),
    ("layout", "How to lay out the project", {"machine-coding"}),
    ("stages", "Stage by stage", {"implementation"}),
    ("twists", "When the interviewer changes the rules", ALL),
    ("mistakes", "Where people lose marks", ALL),
)
PART_NAMES = [p for p, _, _ in PARTS]
PART_TITLE = {p: t for p, t, _ in PARTS}
PART_FOR = {p: f for p, _, f in PARTS}
CODING_LENGTH = 120  # minutes of a machine coding round, as lld_build.LENGTH says

SECTION = re.compile(r"<section\b([^>]*)>(.*?)</section>", re.S)
TAG = re.compile(r"<(/?)([a-zA-Z][a-zA-Z0-9]*)\b((?:[^>\"']|\"[^\"]*\"|'[^']*')*?)(/?)>")
VOID = {"br", "path", "rect", "circle", "line", "polygon", "polyline"}
CODE = re.compile(r'<pre data-code="([A-Za-z_][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)?)"\s*>\s*</pre>')
STAGE = re.compile(r'<h4 data-stage="([a-z0-9-]+)"\s*>(.*?)</h4>', re.S)
TWIST = re.compile(r'<h4 data-twist="([a-z0-9-]+)"\s*>', re.S)
TIMEPLAN = re.compile(r"<figure data-timeplan\s*(?:=\"\")?(?:\s+data-look=\"sketch\")?\s*>\s*</figure>")

ALLOWED_TAGS = sd_chapter.ALLOWED_TAGS | {"small"}
ALLOWED_ATTRS = sd_chapter.ALLOWED_ATTRS | {"part", "formats", "data-code", "data-timeplan", "data-look", "data-stage", "data-twist", "data-lang"}
LANGS = ("java", "python")
ALLOWED_CLASSES = sd_chapter.ALLOWED_CLASSES | {
    "strip", "cls", "changed", "new", "checks", "code",
    # What the new figures draw, for a drawing no kind can make (an exception to the usual kinds).
    "uml", "states", "timeplan", "cls-added", "cls-head", "cls-stereo", "cls-member", "cls-rule", "rel", "dash",
    "rel-filled", "rel-hollow", "rel-open", "tp-bar", "tp-1", "tp-2", "tp-3", "tp-4", "tp-rest", "tp-text", "tp-tick",
    "tp-wide", "tp-tall", "tp-label", "tp-min", "tp-grid", "tp-quiet",
}
MIN_WORDS = 1000


def snake(name):
    """parkElectric -> park_electric, the name the Python reference uses."""
    return re.sub(r"(?<=[a-z0-9])(?=[A-Z])", "_", name).lower()


ATTR = re.compile(r"""([A-Za-z_:][-A-Za-z0-9_:.]*)(?:\s*=\s*(?:"([^"]*)"|'([^']*)'|([^\s"'=<>`]+)))?""")
FORMATS_ATTR = re.compile(r"""\s+formats\s*=\s*(?:"[^"]*"|'[^']*'|[^\s"'=<>`/]+)""", re.I)


def attrs_of(text):
    """The attributes of a tag as HTML reads them: any case of name, value in either quote or none."""
    return {m.group(1).lower(): next((g for g in m.groups()[1:] if g is not None), "") for m in ATTR.finditer(text)}


# Formats: the parts and sentences each room shows


def for_format(html, fmt):
    """The chapter as one format shows it: an element whose `formats` leaves this one out is dropped, with all it holds,
    and no `formats` attribute is left behind."""
    out, pos, skip = [], 0, None  # skip: (tag, depth) of the element being dropped
    depth = 0
    for m in TAG.finditer(html):
        closing, tag, attrs, selfclose = m.group(1), m.group(2).lower(), m.group(3), m.group(4)
        if skip is None:
            out.append(html[pos:m.start()])
        pos = m.end()
        void = tag in VOID or selfclose
        if closing:
            if skip is not None:
                if tag == skip[0] and depth == skip[1]:
                    skip = None
                depth -= 1
                continue
            depth -= 1
            out.append(m.group(0))
            continue
        if skip is not None:
            if not void:
                depth += 1
            continue
        a = attrs_of(attrs)
        if "formats" in a and fmt not in a["formats"].split():
            if void:
                continue
            depth += 1
            skip = (tag, depth)
            continue
        if not void:
            depth += 1
        out.append(FORMATS_ATTR.sub("", m.group(0)))
    if skip is None:
        out.append(html[pos:])
    return "".join(out)


def parts_of(html):
    """[(part, formats, body)] in the order written."""
    found = []
    for m in SECTION.finditer(html):
        a = attrs_of(m.group(1))
        found.append((a.get("part"), a.get("formats", "").split(), m.group(2)))
    return found


# The reference, read for its classes


def _mask_java(text):
    """The source with comments, strings and characters blanked out, same length, so braces and names can be found."""
    out, i, n = list(text), 0, len(text)
    while i < n:
        two = text[i:i + 2]
        if two == "//":
            j = text.find("\n", i)
            j = n if j < 0 else j
        elif two == "/*":
            j = text.find("*/", i + 2)
            j = n if j < 0 else j + 2
        elif text[i] in "\"'":
            if text[i:i + 3] == '"""':
                j = text.find('"""', i + 3)
                j = n if j < 0 else j + 3
            else:
                q, j = text[i], i + 1
                while j < n and text[j] != q and text[j] != "\n":
                    j += 2 if text[j] == "\\" else 1
                j = min(j + 1, n)
        else:
            i += 1
            continue
        for k in range(i, j):
            if out[k] != "\n":
                out[k] = " "
        i = j
    return "".join(out)


def _match_brace(masked, at):
    depth = 0
    for k in range(at, len(masked)):
        if masked[k] == "{":
            depth += 1
        elif masked[k] == "}":
            depth -= 1
            if depth == 0:
                return k
    return len(masked) - 1


def _line_start(text, at):
    return text.rfind("\n", 0, at) + 1


def _with_comments(text, at):
    """Where a declaration starts once the comment and annotations just above it are counted in."""
    start = _line_start(text, at)
    while start > 0:
        prev = _line_start(text, start - 1)
        line = text[prev:start].strip()
        if line.startswith(("/**", "/*", "*", "//", "@")) and line:
            start = prev
        else:
            break
    return start


def _cut(text, start, end):
    """The source from `start` (the start of a line) to `end`, moved left as far as its first line is indented."""
    lines = text[start:end + 1].split("\n")
    indent = len(lines[0]) - len(lines[0].lstrip())
    return "\n".join(l[indent:] if l[:indent].strip() == "" else l.lstrip() for l in lines).rstrip()


JAVA_DECL = re.compile(r"\b(class|interface|enum|record)\s+([A-Z][A-Za-z0-9_]*)([^{;]*)\{")


def java_classes(files):
    """{class: {kind, supers, fields, methods {name: source}, source}} of every class in a Java project."""
    out = {}
    for path, text in files.items():
        if not path.endswith(".java"):
            continue
        masked = _mask_java(text)
        for m in JAVA_DECL.finditer(masked):
            kind, name, header = m.group(1), m.group(2), m.group(3)
            open_at = m.end() - 1
            close_at = _match_brace(masked, open_at)
            clean, parts = _drop_generics(header), ""
            if kind == "record":
                parts, clean = clean[clean.find("(") + 1:clean.rfind(")")], clean[clean.rfind(")") + 1:]
            ext = re.search(r"\bextends\b(.*?)(?:\bimplements\b|$)", clean, re.S)
            imp = re.search(r"\bimplements\b(.*)$", clean, re.S)
            extends = set(re.findall(r"[A-Z][A-Za-z0-9_]*", ext.group(1))) if ext else set()
            implements = set(re.findall(r"[A-Z][A-Za-z0-9_]*", imp.group(1))) if imp else set()
            entry = {"kind": kind, "supers": extends | implements, "extends": extends, "implements": implements,
                     "fields": set(), "field_types": set(re.findall(r"[A-Z][A-Za-z0-9_]*", parts)), "methods": {}, "file": path,
                     "source": _cut(text, _with_comments(text, m.start()), close_at)}
            body_start, k, seg = open_at + 1, open_at + 1, open_at + 1
            depth = 0
            while k < close_at:
                ch = masked[k]
                if ch == "{":
                    head = masked[seg:k]
                    end = _match_brace(masked, k)
                    flat = re.sub(r"@\w+(\([^)]*\))?", " ", head)
                    if re.search(r"\b(class|interface|enum|record)\s+[A-Z]", flat):
                        pass  # a nested class: read by its own match
                    elif "=" in flat.split("(")[0]:
                        # A field whose value has a block in it; the declaration ends at its semicolon.
                        semi = masked.find(";", end)
                        entry["fields"].update(_field_names(masked[seg:semi]))
                        entry["field_types"].update(_field_types(masked[seg:semi]))
                        k = seg = semi + 1
                        continue
                    else:
                        called = re.search(r"([A-Za-z_][A-Za-z0-9_]*)\s*\(", flat)
                        if called:
                            start = _with_comments(text, seg + len(head) - len(head.lstrip()))
                            entry["methods"].setdefault(called.group(1), _cut(text, start, end))
                    k = seg = end + 1
                    continue
                if ch == ";":
                    head = re.sub(r"@\w+(\([^)]*\))?", " ", masked[seg:k])
                    called = re.search(r"([A-Za-z_][A-Za-z0-9_]*)\s*\(", head)
                    if called and "=" not in head.split("(")[0]:
                        start = _with_comments(text, seg + len(masked[seg:k]) - len(masked[seg:k].lstrip()))
                        entry["methods"].setdefault(called.group(1), _cut(text, start, k))
                    elif head.strip():
                        entry["fields"].update(_field_names(head))
                        entry["field_types"].update(_field_types(head))
                    seg = k + 1
                k += 1
            if kind == "record":
                entry["fields"].update(re.findall(r"([a-z][A-Za-z0-9_]*)\s*[,)]", header))
            if kind == "enum":
                first = masked[body_start:close_at].split(";")[0]
                entry["fields"].update(re.findall(r"\b([A-Z][A-Z0-9_]*)\b", first))
            out.setdefault(name, entry)
    return out


def _drop_generics(text):
    return re.sub(r"<[^<>]*(<[^<>]*>[^<>]*)*>", "", text)


def _declarators(decl):
    """`int a = 1, b[] = f(x, y)` -> ["int a", "b"]: each name's part before its value, split at the commas between names."""
    parts, depth, start, decl = [], 0, 0, _drop_generics(decl)
    for i, ch in enumerate(decl):
        depth += ch in "([{"
        depth -= ch in ")]}"
        if ch == "," and depth == 0:
            parts.append(decl[start:i])
            start = i + 1
    parts.append(decl[start:])
    return [re.sub(r"\[\s*\]", " ", p.split("=")[0]) for p in parts]


def _field_names(decl):
    names = set()
    for part in _declarators(decl):
        found = re.findall(r"[A-Za-z_][A-Za-z0-9_]*", part)
        if found:
            names.add(found[-1])
    return names


def _field_types(decl):
    """The class names in a field's type, generic arguments included."""
    head = decl.split("=")[0]
    found = re.findall(r"[A-Za-z_][A-Za-z0-9_]*", _drop_generics(head))
    return set(re.findall(r"[A-Z][A-Za-z0-9_]*", head)) - set(found[-1:])


def python_classes(files):
    """{class: {fields, methods {name: source}, module names, source}} of every class in a Python project."""
    out = {}
    for path, text in files.items():
        if not path.endswith(".py"):
            continue
        try:
            tree = ast.parse(text)
        except SyntaxError:
            continue
        lines = text.split("\n")
        module_names = {t.id for node in tree.body if isinstance(node, (ast.Assign, ast.AnnAssign))
                        for t in (node.targets if isinstance(node, ast.Assign) else [node.target]) if isinstance(t, ast.Name)}

        def source(node):
            first = min([d.lineno for d in getattr(node, "decorator_list", [])] + [node.lineno]) - 1
            return _cut("\n".join(lines), sum(len(l) + 1 for l in lines[:first]), sum(len(l) + 1 for l in lines[:node.end_lineno]) - 2)

        for node in ast.walk(tree):
            if not isinstance(node, ast.ClassDef):
                continue
            fields, methods = set(), {}
            for item in node.body:
                if isinstance(item, (ast.FunctionDef, ast.AsyncFunctionDef)):
                    methods.setdefault(item.name, source(item))
                    for sub in ast.walk(item):
                        for t in _py_targets(sub):
                            if isinstance(t, ast.Attribute) and isinstance(t.value, ast.Name) and t.value.id == "self":
                                fields.add(t.attr)
                else:
                    fields.update(t.id for t in _py_targets(item) if isinstance(t, ast.Name))
            # A dataclass or a named tuple gets a constructor without writing one.
            made = any("dataclass" in ast.unparse(d) for d in node.decorator_list) or any("NamedTuple" in ast.unparse(b_) for b_ in node.bases)
            out.setdefault(node.name, {"fields": fields, "methods": methods, "module": module_names, "file": path, "source": source(node),
                                       "made_init": made})
    return out


def _py_targets(node):
    """Every name a statement assigns to, through tuples, starred names, for loops and with blocks."""
    if isinstance(node, ast.Assign):
        roots = node.targets
    elif isinstance(node, (ast.AnnAssign, ast.AugAssign, ast.For, ast.AsyncFor)):
        roots = [node.target]
    elif isinstance(node, (ast.With, ast.AsyncWith)):
        roots = [i.optional_vars for i in node.items if i.optional_vars is not None]
    else:
        roots = []
    out = []
    while roots:
        t = roots.pop()
        if isinstance(t, (ast.Tuple, ast.List)):
            roots.extend(t.elts)
        elif isinstance(t, ast.Starred):
            roots.append(t.value)
        else:
            out.append(t)
    return out


def read_reference(projects):
    """{"java": classes, "python": classes} from {language: {path: text}}."""
    return {"java": java_classes(projects.get("java", {})), "python": python_classes(projects.get("python", {}))}


MEMBER = re.compile(r"^[+\-#~−]?\s*([A-Za-z_][A-Za-z0-9_]*)\s*(\(|:|$)")


def member_name(text):
    """(name, is a method) of a member as a diagram writes it, or None when it can't be read."""
    m = MEMBER.match(text.strip())
    if not m:
        return None
    return m.group(1), m.group(2) == "("


def _python_member(py, cls_name, name, method):
    if name == cls_name and method:
        return "__init__" in py["methods"] or py.get("made_init", False)
    options = {snake(name), "_" + snake(name), name, "_" + name}
    if method:
        return bool(options & set(py["methods"]))
    return bool(options & (py["fields"] | set(py["methods"]) | py["module"]))


def code_of(ref, name):
    """{"java": source, "python": source} of `Class` or `Class.method`, or the reason it can't be found."""
    cls, _, method = name.partition(".")
    out = {}
    for lang in ("java", "python"):
        found = ref[lang].get(cls)
        if found is None:
            return f"{name}: no class {cls} in the {lang} reference"
        if not method:
            out[lang] = found["source"]
            continue
        if lang == "java":
            src = found["methods"].get(method)
        else:
            src = next((found["methods"][n] for n in (("__init__",) if method == cls else (snake(method), "_" + snake(method), method)) if n in found["methods"]), None)
        if src is None:
            return f"{name}: {cls} has no method {method if lang == 'java' else snake(method)} in the {lang} reference"
        out[lang] = src
    return out


# Drawing


def _resolve(nodes):
    return [{"id": n, "label": n} if isinstance(n, str) else {**n, "label": n.get("label", n["id"])} for n in nodes]


def _graph(fig):
    nodes = _resolve(fig["nodes"])
    box = tuple(fig.get("box", (142, 56) if any(n.get("kind") == "decision" for n in nodes) else (138, 48)))
    return nodes, figs.graph_layout(nodes, fig["edges"], across=fig.get("direction") == "across", box=box, gap=fig.get("gap", 40))


def draw(fig):
    kind, label = fig["kind"], fig.get("caption", "")
    if kind == "classes":
        return figs.classes_svg(figs.classes_layout(fig["classes"], fig.get("relations", [])), fig["classes"], label)
    if kind == "states":
        return figs.states_svg(figs.states_layout(fig["states"], fig["transitions"]), fig["states"], label)
    if kind == "graph":
        nodes, layout = _graph(fig)
        return figs.graph_svg(layout, nodes, label)
    if kind == "sequence":
        # A call too short to see as a bar still gets one, and a call to itself that ends a bar sits inside it. Labels
        # keep off the lifelines a call passes, and the actor that starts it all draws no bar.
        return figs.sequence_svg(_resolve(fig["actors"]), fig["messages"], label, min_bar=18, self_tail=10,
                                 pad=14, lift=2, clear_lives=True, entry_bar=False, foot=12)
    if kind == "cells":
        return figs.cells_html(fig)
    if kind == "schema":
        return figs.schema_html(fig)
    raise ValueError(f"unknown figure kind {kind}")


def drawing_problems(fig):
    kind = fig["kind"]
    if kind == "classes":
        layout = figs.classes_layout(fig["classes"], fig.get("relations", []))
        return figs.classes_problems(layout) + _wide(layout["size"][0])
    if kind == "states":
        layout = figs.states_layout(fig["states"], fig["transitions"])
        return figs.layout_problems(layout) + _wide(layout["size"][0])
    if kind == "graph":
        _, layout = _graph(fig)
        return figs.layout_problems(layout) + _wide(layout["size"][0])
    if kind == "sequence":
        return sd_chapter._width_problems(draw(fig))
    return []


def _wide(width):
    return [f"is {width:.0f} wide, over 680: its text would shrink. Shorten its labels or show fewer things."] if width > 680 else []


def timeplan(b, look=None):
    stages = [{"title": s["title"], "minutes": s.get("minutes", {}).get("machine-coding", 0)} for s in b["stages"]]
    if look == "sketch":
        return _timeplan_sketch(stages)
    return figs.timeplan_svg(stages, CODING_LENGTH, f"Time plan for a {CODING_LENGTH} minute round")


def _timeplan_sketch(stages):
    """The same plan drawn by hand, in the sketch look: a step down for each stage, as long as its minutes."""
    rows = [(s["title"], s["minutes"]) for s in stages if s["minutes"]]
    spare = CODING_LENGTH - sum(minutes for _, minutes in rows)
    if spare > 0:
        rows.append(("Test and tidy", spare))
    left, scale, tall = 190, 420 / max(CODING_LENGTH, sum(minutes for _, minutes in rows)), 48
    parts, at = [], 0
    for i, (title, minutes) in enumerate(rows):
        x, y, rest = left + at * scale, i * tall, spare > 0 and i == len(rows) - 1
        shapes = [f"rect {x:.1f} {y} {minutes * scale:.1f} 36 fill round", f"text 0 {y + 8} 16 {title[:40]}"]
        # A bar too short for its minutes has them beside it.
        inside = minutes * scale >= 60
        shapes.append(f"text {x + minutes * scale / 2 - 22 if inside else x + minutes * scale + 8:.1f} {y + 9} 15 {minutes} min")
        parts.append({"id": f"part-{i + 1}", "name": title, "tone": "good" if rest else ("accent", "c2", "c4")[i % 3], "shapes": shapes})
        at += minutes
    # The titles and the minutes beside a bar are in ink; only the bars carry a colour.
    words = [s for p in parts for s in p["shapes"] if s.startswith("text")]
    for p in parts:
        p["shapes"] = [s for s in p["shapes"] if not s.startswith("text")]
    foot = len(rows) * tall + 4
    words += [f"arrow {left} {foot} {left + at * scale + 14:.1f} {foot}", f"text {left - 4} {foot + 8} 14 0", f"text {left + at * scale - 48:.1f} {foot + 8} 14 {at} min"]
    parts.append({"id": "words", "name": "the stages and their minutes", "shapes": words})
    fig = {"id": "timeplan", "form": "picture", "title": f"Time plan for a {CODING_LENGTH} minute round", "look": "sketch",
           "reveal": [{"id": "plan", "role": "answer"}], "picture": {"sketch": {"parts": parts}}}
    return written.sketch(fig)["svg"]


# Building


def figure_id(attrs):
    a = attrs_of(attrs)
    if "data-timeplan" in a:
        return "timeplan"
    return a.get("data-figure") or a.get("id")


def _numbering(html):
    return {fid: i + 1 for i, fid in enumerate(figure_id(m.group(1)) or f"#{k}" for k, m in enumerate(sd_chapter.FIGURE_TAG.finditer(html)))}


def _code_html(sources):
    return "".join(f'<pre class="code" data-lang="{lang}"><code>{escape(sources[lang], quote=False)}</code></pre>' for lang in ("java", "python"))


def _checks(topic):
    items = "".join(f"<li>{escape(c)}</li>" for c in topic["checks"])
    return f'<div class="checks"><p class="lead"><strong>{escape(topic["headline"])}</strong></p><ul>{items}</ul></div>'


def build(html, b, projects, topics, written_figures=None):
    """{format: {"parts": [{part, title, html}]}} for each format the question offers, the checks of that format's round
    first. `projects` is {language: {path: text}}; `topics` is catalog/topics/build-formats.yaml."""
    ref = read_reference(projects)
    stages = {s["id"]: (i + 1, s) for i, s in enumerate(b["stages"])}
    direct = written_figures is not None
    figures = {f["id"]: f for f in written_figures or [] if not f["id"].endswith("-map")} if direct else b.get("figures", {})
    by_format = {t["format"]: t for t in topics}
    out = {}
    for fmt in b["formats"]:
        text = for_format(html, fmt)
        numbers = _numbering(text)
        text = sd_chapter.FIG_REF.sub(lambda m: f"Figure {numbers[m.group(1)]}", text)

        def code(m):
            found = code_of(ref, m.group(1))
            if isinstance(found, str):
                raise ValueError(found)
            return _code_html(found)

        text = CODE.sub(code, text)

        def stage(m):
            n, s = stages[m.group(1)]
            minutes = s.get("minutes", {}).get("implementation")
            about = f' <span class="note">· about {minutes} min</span>' if minutes else ""
            return f'<h4 data-stage="{m.group(1)}">Stage {n} · {escape(s["title"])}{about}</h4>'

        text = STAGE.sub(stage, text)

        def figure(m):
            attrs, inner = m.group(1), m.group(2)
            fid = figure_id(attrs)
            n = numbers.get(fid)
            a = attrs_of(attrs)
            if "data-timeplan" in a:
                drawing = timeplan(b, a.get("data-look"))
                return f'<figure{written.figure_attrs(drawing)}><div class="plate">{drawing}</div><figcaption><b>Figure {n}.</b> Where the {CODING_LENGTH} minutes go</figcaption></figure>'
            if "data-figure" in a and direct:
                fig = figures[a["data-figure"]]
                drawing = written.draw(fig, figures, {}, {}, build=True)
                return f'<figure{written.figure_attrs(drawing)}><div class="plate">{drawing}</div><figcaption><b>Figure {n}.</b> {escape(written.text(fig, fig.get("caption") or fig["title"], {}))}</figcaption></figure>'
            if "data-figure" in a:
                fig = figures[a["data-figure"]]
                return f'<figure><div class="plate">{draw(fig)}</div><figcaption><b>Figure {n}.</b> {escape(fig.get("caption", ""))}</figcaption></figure>'
            cap = re.search(r"<figcaption>(.*?)</figcaption>", inner, re.S)
            body = re.sub(r"<figcaption>.*?</figcaption>", "", inner, flags=re.S)
            return f'<figure class="table"><div class="plate">{body}</div><figcaption><b>Figure {n}.</b> {cap.group(1) if cap else ""}</figcaption></figure>'

        text = sd_chapter.FIGURE_TAG.sub(figure, text)
        topic = by_format[fmt]
        parts = [{"part": "checks", "title": topic["title"], "html": _checks(topic)}]
        for part, _, body in parts_of(text):
            parts.append({"part": part, "title": PART_TITLE[part], "html": body.strip()})
        out[fmt] = {"parts": parts}
    return out


def written_problems(html, written_figures, outside, math):
    """The Build chapter's figure checks when its figures stay in format 1."""
    figures = {f["id"]: f for f in written_figures if not f["id"].endswith("-map")}
    fails = []
    for name in re.findall(r'data-figure="([^"]+)"', html):
        if name not in figures:
            fails.append(f"figure {name} is not in figures.yaml")
    for name in figures:
        if f'data-figure="{name}"' not in html:
            fails.append(f"figure {name} is in figures.yaml but no format shows it")
    for name, fig in figures.items():
        try:
            fails += [f"figure {name}: {problem}" for problem in written.drawing_problems(fig, figures, {}, {}, build=True)]
        except (KeyError, ValueError, IndexError) as error:
            fails.append(f"figure {name}: cannot be drawn ({error})")
    return fails


# Checks


class _Scan(sd_chapter._Scan):
    def handle_starttag(self, tag, attrs):
        if tag not in ALLOWED_TAGS:
            self.fails.append(f"tag <{tag}> is not allowed")
        for name, value in attrs:
            if name.lower() not in ALLOWED_ATTRS:
                self.fails.append(f"<{tag}> has attribute {name}, which is not allowed")
            if name == "class":
                for c in (value or "").split():
                    if c not in ALLOWED_CLASSES:
                        self.fails.append(f"<{tag}> has class {c}, which the page does not style")
            if name == "formats":
                for f in (value or "").split():
                    if f not in FORMATS:
                        self.fails.append(f"<{tag}> names the format {f}; the formats are {', '.join(FORMATS)}")
        if tag not in VOID:
            self.stack.append(tag)


def _plain(html):
    return re.sub(r"\s+", " ", re.sub(r"<[^>]+>", " ", html)).strip()


def _tables(html):
    """[(headers, rows)] of each table, as plain text."""
    out = []
    for t in re.findall(r"<table\b.*?</table>", html, re.S):
        rows = re.findall(r"<tr\b.*?</tr>", t, re.S)
        cells = [[_plain(c) for c in re.findall(r"<t[hd]\b[^>]*>(.*?)</t[hd]>", r, re.S)] for r in rows]
        if cells:
            out.append((cells[0], cells[1:]))
    return out


def _words(text):
    return re.sub(r"[^a-z' ]", "", text.lower().replace(",", " ")).split()


def _has_table(html, headers):
    want = [" ".join(_words(h)) for h in headers]
    return next((rows for head, rows in _tables(html) if [" ".join(_words(h)) for h in head][:len(want)] == want), None)


def problems(html, b, projects, topics, outside, math):
    """What is wrong with a chapter, its figures and their truth against the reference."""
    fails = []
    offered = b["formats"]
    figures = b.get("figures", {})
    stage_ids = [s["id"] for s in b["stages"]]
    twist_ids = [t["id"] for t in b["twists"]]
    scan = _Scan()
    scan.feed(html)
    fails += scan.fails
    if scan.stack:
        fails.append(f"tags left open: {scan.stack}")
    text = " ".join(scan.text)
    for pattern, why in ((outside, "mentions or links an outside site"), (math, "math markup; write plain text or backticks")):
        found = pattern.search(text)
        if found:
            fails.append(f"chapter.html: {why} ({found.group(0)})")
    words = len(_plain(re.sub(r"<pre\b.*?</pre>", " ", html, flags=re.S)).split())
    if words < MIN_WORDS:
        fails.append(f"the chapter is {words} words; a solution explains, so at least {MIN_WORDS}")
    outside_sections = re.sub(r"<section\b.*?</section>", "", html, flags=re.S)
    if _plain(outside_sections):
        fails.append("chapter.html has text outside its sections: everything is in a <section part=…>")

    # Topics: what each format's round checks.
    have = {t.get("format") for t in topics}
    for fmt in offered:
        if fmt not in have:
            fails.append(f"topics/build-formats.yaml says nothing about {fmt}")

    # Parts: order, formats, what each must have.
    parts = parts_of(html)
    names = [p for p, _, _ in parts]
    for p in names:
        if p not in PART_NAMES:
            fails.append(f'part "{p}" is not a part; the parts are {", ".join(PART_NAMES)}')
    known = [p for p in names if p in PART_NAMES]
    if len(set(known)) != len(known):
        fails.append(f"a part appears twice: {known}")
    if known != sorted(known, key=PART_NAMES.index):
        fails.append(f"parts out of order: {known}; the order is {', '.join(PART_NAMES)}")
    by_part = {}
    for p, fmts, body in parts:
        if p not in PART_NAMES:
            continue
        by_part[p] = (fmts, body)
        if not fmts:
            fails.append(f"part {p} names no formats")
        for f in fmts:
            if f not in offered:
                fails.append(f"part {p} names {f}, which this question doesn't offer")
            elif f not in PART_FOR[p]:
                fails.append(f"part {p} is not for {f}; it is for {', '.join(x for x in FORMATS if x in PART_FOR[p])}")
    for p in PART_NAMES:
        for f in offered:
            if f in PART_FOR[p] and f not in by_part.get(p, ([], ""))[0]:
                fails.append(f"part {p} is missing for {f}")

    ref = read_reference(projects)
    diagram_classes = [c for fig in figures.values() if fig["kind"] == "classes" for c in fig["classes"]]

    def part_for(p, f):
        fmts, body = by_part.get(p, ([], ""))
        return for_format(body, f) if f in fmts else None

    for f in offered:
        where = f"for {f}"
        body = part_for("clarify", f)
        if body is not None:
            if body.count('class="talk"') < 3:
                fails.append(f"clarify {where} needs at least 3 questions and answers, as talk blocks")
            if "<ul>" not in body and "<ol>" not in body and "<table" not in body:
                fails.append(f"clarify {where} needs what will be built and what is left out, as a list")
        body = part_for("classes", f)
        if body is not None:
            rows = _has_table(body, ["Class", "Owns", "Does", "Doesn't"])
            if rows is None:
                fails.append(f"classes {where} needs a table with the columns Class, Owns, Does, Doesn't")
            else:
                listed = {r[0] for r in rows if r}
                drawn = {c["name"] for c in diagram_classes}
                for name in sorted(drawn - listed):
                    fails.append(f"classes {where}: {name} is in the diagram but has no row")
                for name in sorted(listed - drawn):
                    fails.append(f"classes {where}: {name} has a row but is not in the diagram")
        body = part_for("diagram", f)
        if body is not None:
            used = [figures.get(n, {}).get("kind") for n in re.findall(r'data-figure="([^"]+)"', body)]
            if used.count("classes") != 1:
                fails.append(f"diagram {where} needs exactly one classes figure, found {used.count('classes')}")
        body = part_for("flows", f)
        if body is not None:
            used = [figures.get(n, {}).get("kind") for n in re.findall(r'data-figure="([^"]+)"', body)]
            if "sequence" not in used:
                fails.append(f"flows {where} needs a sequence figure of the main path")
        body = part_for("patterns", f)
        if body is not None and _has_table(body, ["Pattern", "Where", "What it makes cheap"]) is None:
            fails.append(f"patterns {where} needs a table with the columns Pattern, Where, What it makes cheap")
        body = part_for("choices", f)
        if body is not None and _has_table(body, ["Choice", "Why", "Instead and why not"]) is None:
            fails.append(f"choices {where} needs a table with the columns Choice, Why, Instead and why not")
        body = part_for("concurrency", f)
        if body is not None and "lock" not in _plain(body).lower():
            fails.append(f"concurrency {where} must say where the lock goes")
        body = part_for("layout", f)
        if body is not None:
            if not re.search(r"<pre(?![^>]*data-code)[\s>]", body):
                fails.append(f"layout {where} needs the project as a tree in a <pre>")
            if not TIMEPLAN.search(body):
                fails.append(f"layout {where} needs the time plan: <figure data-timeplan></figure>")
        body = part_for("stages", f)
        if body is not None:
            found = STAGE.findall(body)
            if [s for s, _ in found] != stage_ids:
                fails.append(f"stages {where} needs one <h4 data-stage> for each stage in the order {', '.join(stage_ids)}, found {[s for s, _ in found]}")
            for chunk in re.split(r"(?=<h4 data-stage=)", body)[1:]:
                sid = re.match(r'<h4 data-stage="([^"]+)"', chunk).group(1)
                if not CODE.search(chunk):
                    fails.append(f"stage {sid} {where} needs at least one data-code block")
        body = part_for("twists", f)
        if body is not None:
            found = TWIST.findall(body)
            if found != twist_ids:
                fails.append(f"twists {where} needs one <h4 data-twist> for each twist in the order {', '.join(twist_ids)}, found {found}")
            for chunk in re.split(r"(?=<h4 data-twist=)", body)[1:]:
                tid = re.match(r'<h4 data-twist="([^"]+)"', chunk).group(1)
                drawn = any(figures.get(n, {}).get("kind") == "picture" for n in re.findall(r'data-figure="([^"]+)"', chunk))
                if not drawn and not re.search(r'<div class="strip">\s*<div class="cls\b', chunk):
                    fails.append(f"twist {tid} {where} needs a picture figure or a div.strip of div.cls: the classes it changes and the ones it leaves alone")
        body = part_for("mistakes", f)
        if body is not None and len(re.findall(r"<li\b", body)) < 4:
            fails.append(f"mistakes {where} needs at least 4, as a list")

    # Figures: each one named exists, is used, and is introduced by a sentence in each format that shows it.
    used_anywhere = set()
    for f in offered:
        text_f = for_format(html, f)
        ids = [figure_id(m.group(1)) for m in sd_chapter.FIGURE_TAG.finditer(text_f)]
        if None in ids:
            fails.append(f"for {f}: a <figure> names no data-figure, data-timeplan or id")
        for fid in sorted({i for i in ids if i and ids.count(i) > 1}):
            fails.append(f"for {f}: figure {fid} appears twice")
        for fid in ids:
            if fid and fid != "timeplan" and f"{{{{fig:{fid}}}}}" not in text_f:
                fails.append(f"for {f}: no sentence introduces figure {fid}: say {{{{fig:{fid}}}}}")
        for ref_id in sd_chapter.FIG_REF.findall(text_f):
            if ref_id not in ids:
                fails.append(f"for {f}: {{{{fig:{ref_id}}}}} names no figure that {f} shows")
        used_anywhere.update(re.findall(r'data-figure="([^"]+)"', text_f))
    for name in re.findall(r'data-figure="([^"]+)"', html):
        if name not in figures:
            fails.append(f"figure {name} is not in build.yaml")
    for name in figures:
        if name not in used_anywhere:
            fails.append(f"figure {name} is in build.yaml but no format shows it")

    # References that must resolve.
    for name in CODE.findall(html):
        found = code_of(ref, name)
        if isinstance(found, str):
            fails.append(f"data-code {found}")
    for tag in re.findall(r"<pre\b[^>]*data-code[^>]*>.*?</pre>", html, re.S):
        if not CODE.fullmatch(tag):
            fails.append(f"{tag[:60]}: a data-code block is empty and names Class or Class.method")
    # A block for one code language is shown only to its readers, so each one has its twin in the other language.
    for tag in re.findall(r"<[^>]*\bdata-lang=\"[^\"]*\"[^>]*>", html):
        if not tag.startswith("<pre ") or re.search(r'data-lang="([^"]*)"', tag).group(1) not in LANGS:
            fails.append(f"{tag[:60]}: data-lang goes on a <pre> and is java or python")
    for name, _, body in parts_of(html):
        langs = re.findall(r'<pre [^>]*data-lang="(java|python)"', body)
        if langs.count("java") != langs.count("python"):
            fails.append(f"part {name} has {langs.count('java')} Java and {langs.count('python')} Python blocks: each needs its twin")
    for sid, _ in STAGE.findall(html):
        if sid not in stage_ids:
            fails.append(f"data-stage {sid} is not a stage")
    for tid in TWIST.findall(html):
        if tid not in twist_ids:
            fails.append(f"data-twist {tid} is not a twist")
    for name, fig in figures.items():
        fails += [f"figure {name}: {p}" for p in figure_problems(fig, stage_ids)]
        try:
            fails += [f"figure {name}: {p}" for p in drawing_problems(fig)]
        except (KeyError, ValueError, IndexError) as e:
            fails.append(f"figure {name}: cannot be drawn ({e})")

    # The diagram is true: what it draws is in the reference, and the reference has nothing it leaves out.
    fails += diagram_problems(diagram_classes, [r for fig in figures.values() if fig["kind"] == "classes" for r in fig.get("relations", [])], ref)
    return fails


def figure_problems(fig, stage_ids):
    """What a figure's data says that can't be true, before it is drawn."""
    fails, kind = [], fig["kind"]
    if kind == "classes":
        names = [c["name"] for c in fig["classes"]]
        if len(set(names)) != len(names):
            fails.append("a class appears twice")
        for c in fig["classes"]:
            if c.get("stage") and c["stage"] not in stage_ids:
                fails.append(f"{c['name']}: stage {c['stage']} is not a stage")
            for m in c.get("fields", []) + c.get("methods", []):
                t = figs.member_text(m)
                if isinstance(m, dict) and m.get("stage") and m["stage"] not in stage_ids:
                    fails.append(f"{c['name']}.{t}: stage {m['stage']} is not a stage")
                if t.count("(") != t.count(")") or t.count("<") != t.count(">"):
                    fails.append(f"{c['name']}: '{t}' is cut short (in YAML, quote a member with a comma in it)")
                if member_name(t) is None:
                    fails.append(f"{c['name']}: can't read the member '{t}'; write 'name: Type' or 'name(params)'")
            for m in c.get("fields", []):
                read = member_name(figs.member_text(m))
                if read and read[1]:
                    fails.append(f"{c['name']}: '{figs.member_text(m)}' is a method, listed with the fields")
            for m in c.get("methods", []):
                read = member_name(figs.member_text(m))
                if read and not read[1]:
                    fails.append(f"{c['name']}: '{figs.member_text(m)}' is a field, listed with the methods")
        for r in fig.get("relations", []):
            for end in ("from", "to"):
                if r[end] not in names:
                    fails.append(f"relation {r['from']} -> {r['to']} names {r[end]}, which is not in the figure")
    elif kind == "states":
        ids = [s["id"] for s in fig["states"]]
        if sum(1 for s in fig["states"] if s.get("start")) != 1:
            fails.append("exactly one state has start: true")
        for t in fig["transitions"]:
            for end in ("from", "to"):
                if t[end] not in ids:
                    fails.append(f"transition {t['from']} -> {t['to']} names {t[end]}, which is not a state")
    elif kind == "graph":
        ids = {(n if isinstance(n, str) else n["id"]) for n in fig["nodes"]}
        for e in fig["edges"]:
            if e["from"] not in ids or e["to"] not in ids:
                fails.append(f"edge {e['from']} -> {e['to']} names a node that is not in the figure")
    elif kind == "sequence":
        actors = {(a if isinstance(a, str) else a["id"]) for a in fig["actors"]}
        for m in fig["messages"]:
            for end in (m["from"], m.get("to") or m["from"]):
                if end not in actors:
                    fails.append(f"message names {end}, who is not an actor")
    elif kind == "schema":
        for t in fig["tables"]:
            for r in t.get("rows", []):
                if len(r) != len(t["columns"]):
                    fails.append(f"{t['name']}: a sample row has {len(r)} values for {len(t['columns'])} columns")
    return fails


def diagram_problems(classes, relations, ref):
    """Every class drawn is in both references with the members drawn; every Java class is drawn. An interface may be
    absent from Python, where any class with the method will do."""
    fails = []
    java, py = ref["java"], ref["python"]
    if not classes:
        return ["no classes figure: every chapter has a class diagram"]
    drawn = {c["name"] for c in classes}
    for c in classes:
        name = c["name"]
        j, p = java.get(name), py.get(name)
        if j is None:
            fails.append(f"diagram: {name} is not a class in the Java reference")
        interface = c.get("stereotype") == "interface"
        if p is None and not interface:
            fails.append(f"diagram: {name} is not a class in the Python reference")
        if c.get("stereotype") == "interface" and j is not None and j["kind"] != "interface":
            fails.append(f"diagram: {name} is drawn as an interface, but Java declares a {j['kind']}")
        for key in ("fields", "methods"):
            for m in c.get(key, []):
                read = member_name(figs.member_text(m))
                if not read:
                    continue
                member, method = read
                if j is not None:
                    have = j["methods"] if method else j["fields"]
                    # A record has its constructor without writing one; so does a class without one, if it takes nothing.
                    made = method and member == name and (j["kind"] == "record" or (name not in j["methods"] and "()" in figs.member_text(m).replace(" ", "")))
                    if member not in have and not made:
                        fails.append(f"diagram: {name}.{member} is not a {'method' if method else 'field'} of {name} in Java")
                if p is not None and not _python_member(p, name, member, method):
                    fails.append(f"diagram: {name}.{member} is not on {name} in Python (looked for {snake(member)})")
    for name in sorted(set(java) - drawn):
        fails.append(f"diagram: the Java reference has a class {name} that the diagram leaves out")
    fails += relation_problems(relations, java)
    return fails


def relation_problems(relations, java):
    """Each relation says what the Java code does. implements and extends are the class's own header. owns, holds and
    knows are a field whose type is the other class (or one of its subtypes); owns makes it with `new`, holds is handed
    it and never makes one. uses names the other class somewhere in its code."""
    fails = []
    below = {n: set() for n in java}  # every class under a type, through any number of steps
    for n in java:
        seen, todo = set(), list(java[n]["supers"])
        while todo:
            s = todo.pop()
            if s in java and s not in seen:
                seen.add(s)
                todo += java[s]["supers"]
        for s in seen:
            below[s].add(n)
    for r in relations:
        a, b, kind = r["from"], r["to"], r["kind"]
        if a not in java or b not in java:
            continue
        j, said = java[a], f"diagram: {a} {kind} {b}"
        kinds = {b} | below[b]
        if kind in ("implements", "extends"):
            if b not in j[kind]:
                other = "extends" if kind == "implements" else "implements"
                fails.append(f"{said}, but the Java class {'says ' + other if b in j[other] else "doesn't say so"}")
            continue
        if kind == "uses":
            if not re.search(rf"\b{b}\b", _mask_java(j["source"])):
                fails.append(f"{said}, but {a} never names {b} in Java")
            continue
        if not kinds & j["field_types"]:
            fails.append(f"{said}, but no field of {a} in Java holds a {b}")
            continue
        makes = any(re.search(rf"\bnew\s+{k}\s*[(<]", _mask_java(j["source"])) for k in kinds)
        if kind == "owns" and not makes:
            fails.append(f"{said}, but {a} never makes a {b} in Java: it is handed one, so it holds it")
        if kind == "holds" and makes:
            fails.append(f"{said}, but {a} makes its own {b} in Java, so it owns it")
    return fails
