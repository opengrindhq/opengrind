"""A Codebase question's chapter.html: how a strong run goes. codebase.py calls `problems`; the build calls `build`.

It keeps a Build chapter's rules (lld_chapter.py) for tags, attributes, classes, `formats` marks, `{{fig:…}}` and
`<pre data-code="Class.method">`, with three differences:
- a part's id is `orient` (what to read first), one of the question's phase ids, or `traps` (the assistant's usual mistakes
  and the test that catches each), in that order;
- the formats are Codebase's;
- real projects mix classes and functions, so `Queries.criticalPath` finds, in Python, a method of the class Queries, or else
  the function critical_path in the module named after the class (queries.py), or else in the one module that has a function
  of that name (reader.py's read_spans for LogReader.readSpans); `Queries` alone finds that module.
"""
import ast, re

import lld_chapter as lc
import sd_chapter

FORMATS = ("inherited-project", "code-reading", "assessment", "on-your-own")
MIN_WORDS = 500
TITLES = {"orient": "Before you change anything", "traps": "Where the assistant goes wrong"}


class _Scan(lc._Scan):
    def handle_starttag(self, tag, attrs):
        if tag not in lc.ALLOWED_TAGS:
            self.fails.append(f"tag <{tag}> is not allowed")
        for name, value in attrs:
            if name.lower() not in lc.ALLOWED_ATTRS:
                self.fails.append(f"<{tag}> has attribute {name}, which is not allowed")
            if name == "class":
                for c in (value or "").split():
                    if c not in lc.ALLOWED_CLASSES:
                        self.fails.append(f"<{tag}> has class {c}, which the page does not style")
            if name == "formats":
                for f in (value or "").split():
                    if f not in FORMATS:
                        self.fails.append(f"<{tag}> names the format {f}; the formats are {', '.join(FORMATS)}")
        if tag not in lc.VOID:
            self.stack.append(tag)


def python_functions(files):
    """{module stem: {"functions": {name: source}, "source": text}} of every Python file's top-level functions."""
    out = {}
    for path, text in files.items():
        if not path.endswith(".py"):
            continue
        try:
            tree = ast.parse(text)
        except SyntaxError:
            continue
        funcs = {node.name: ast.get_source_segment(text, node) for node in tree.body if isinstance(node, (ast.FunctionDef, ast.AsyncFunctionDef))}
        out.setdefault(path.rsplit("/", 1)[-1][:-3], {"functions": funcs, "source": text.rstrip()})
    return out


def code_of(ref, modules, name):
    """{"java": source, "python": source} of `Class` or `Class.method`, or the reason it can't be found."""
    found = lc.code_of(ref, name)
    if not isinstance(found, str) or name.partition(".")[0] in ref["python"]:
        return found
    # No such Python class: the module named after it, or a function in it.
    cls, _, method = name.partition(".")
    java = ref["java"].get(cls)
    if java is None:
        return f"{name}: no class {cls} in the java reference"
    src = java["methods"].get(method) if method else java["source"]
    if src is None:
        return f"{name}: {cls} has no method {method} in the java reference"
    names = (lc.snake(method), "_" + lc.snake(method), method) if method else ()
    module = modules.get(lc.snake(cls))
    if module is None and method:
        # A project names its modules as it likes (reader.py for LogReader): then the one module with that function.
        holders = [m for m in modules.values() if any(n in m["functions"] for n in names)]
        if len(holders) > 1:
            return f"{name}: no class {cls} and no module {lc.snake(cls)}.py in the python reference, and {len(holders)} modules have a function {lc.snake(method)}"
        module = holders[0] if holders else None
    if module is None:
        return f"{name}: no class {cls}, no module {lc.snake(cls)}.py" + (f" and no module with a function {lc.snake(method)}" if method else "") + " in the python reference"
    if not method:
        return {"java": src, "python": module["source"]}
    py = next((module["functions"][n] for n in names if n in module["functions"]), None)
    if py is None:
        return f"{name}: neither a class {cls} nor a function {lc.snake(method)} in {lc.snake(cls)}.py in the python reference"
    return {"java": src, "python": py}


def part_names(b):
    return ["orient", *[p["id"] for p in b["phases"]], "traps"]


def runs(b, fmt, phase):
    """Whether a format runs a phase (codebase.schema.json formats)."""
    if fmt == "assessment":
        return phase["kind"] in ("fix", "build")
    return phase["kind"] != "explain" or fmt in ("code-reading", "on-your-own")


def problems(html, b, projects, outside, math):
    """What is wrong with a Codebase chapter. `projects` is {language: {path: text}} of the reference."""
    fails = []
    offered = b["formats"]
    scan = _Scan()
    scan.feed(html)
    fails += scan.fails
    if scan.stack:
        fails.append(f"tags left open: {scan.stack}")
    text = " ".join(scan.text)
    for pattern, why in ((outside, "mentions or links an outside site"), (math, "math markup; write plain text or backticks")):
        found = pattern.search(text)
        if found:
            fails.append(f"{why} ({found.group(0)})")
    words = len(lc._plain(re.sub(r"<pre\b.*?</pre>", " ", html, flags=re.S)).split())
    if words < MIN_WORDS:
        fails.append(f"the chapter is {words} words; at least {MIN_WORDS}")
    if lc._plain(re.sub(r"<section\b.*?</section>", "", html, flags=re.S)):
        fails.append("text outside its sections: everything is in a <section part=…>")

    order = part_names(b)
    parts = lc.parts_of(html)
    names = [p for p, _, _ in parts]
    for p in names:
        if p not in order:
            fails.append(f'part "{p}" is not a part; the parts are {", ".join(order)}')
    known = [p for p in names if p in order]
    if len(set(known)) != len(known):
        fails.append(f"a part appears twice: {known}")
    elif known != sorted(known, key=order.index):
        fails.append(f"parts out of order: {known}; the order is {', '.join(order)}")
    by_part = {p: fmts for p, fmts, _ in parts if p in order}
    for p, fmts in by_part.items():
        if not fmts:
            fails.append(f"part {p} names no formats")
        for f in fmts:
            if f not in offered:
                fails.append(f"part {p} names {f}, which this question doesn't offer")
    phases = {p["id"]: p for p in b["phases"]}
    for f in offered:
        for pid, phase in phases.items():
            if runs(b, f, phase) and f not in by_part.get(pid, []):
                fails.append(f"part {pid} is missing for {f}")
        if f not in by_part.get("traps", []):
            fails.append(f"part traps is missing for {f}")

    ref, modules = lc.read_reference(projects), python_functions(projects.get("python", {}))
    for name in lc.CODE.findall(html):
        found = code_of(ref, modules, name)
        if isinstance(found, str):
            fails.append(f'data-code="{name}": {found}')
    numbered = {lc.figure_id(m.group(1)) for m in sd_chapter.FIGURE_TAG.finditer(html)}
    for fid in sd_chapter.FIG_REF.findall(html):
        if fid not in numbered:
            fails.append(f"{{{{fig:{fid}}}}} names no figure")
    for m in sd_chapter.FIGURE_TAG.finditer(html):
        if "data-figure" in lc.attrs_of(m.group(1)):
            fails.append("a Codebase chapter's figures are tables in a <figure id=…>; it has no figure data")
    return [f"chapter.html: {p}" for p in fails]


def build(html, b, projects):
    """{format: {"parts": [{part, title, html}]}} for each format the question offers, code filled in and figures numbered."""
    ref, modules = lc.read_reference(projects), python_functions(projects.get("python", {}))
    titles = {**TITLES, **{p["id"]: p["title"] for p in b["phases"]}}
    out = {}
    for fmt in b["formats"]:
        text = lc.for_format(html, fmt)
        numbers = lc._numbering(text)
        text = sd_chapter.FIG_REF.sub(lambda m: f"Figure {numbers[m.group(1)]}", text)
        def code(m):
            found = code_of(ref, modules, m.group(1))
            if isinstance(found, str):
                raise ValueError(found)
            return lc._code_html(found)

        text = lc.CODE.sub(code, text)

        def figure(m):
            n = numbers.get(lc.figure_id(m.group(1)))
            inner = m.group(2)
            cap = re.search(r"<figcaption>(.*?)</figcaption>", inner, re.S)
            body = re.sub(r"<figcaption>.*?</figcaption>", "", inner, flags=re.S)
            return f'<figure class="table"><div class="plate">{body}</div><figcaption><b>Figure {n}.</b> {cap.group(1) if cap else ""}</figcaption></figure>'

        text = sd_chapter.FIGURE_TAG.sub(figure, text)
        parts = [{"part": part, "title": titles[part], "html": body.strip()} for part, _, body in lc.parts_of(text)]
        if parts:
            out[fmt] = {"parts": parts}
    return out
