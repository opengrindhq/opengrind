"""solution.md of a design question written as a story: the small Markdown it may use, read into sections and blocks.

`parse` splits the page at its `##` and `###` headings, each with its `{#id}`, and reads each section's blocks; it returns
(sections, problems). `inline` turns one line of text into HTML. Nothing else of Markdown is read: what isn't listed here
is a problem, so the page never holds something a reader would show differently.

Blocks: a paragraph; a list (`- ` or `1. `, one level, a line indented by two spaces carries on the item); a pipe table; a
fenced code block (sql, json or text); `> Think first: <question>` on one line; a `> Know first:` box; a line holding only
`{{figure: id}}`, `{{figure: id@group}}`, `{{levels}}`, `{{check-yourself}}` or `{{all-numbers}}`.
A Build question's only: a java block followed at once by its python twin, read as one block; a line holding only
`{{code: Class}}`, `{{code: Class.method}}` or `{{timeplan}}`.
Inline: **bold**, *italic*, `code`, [text](pattern:<id>), {{id}} (a number), {{fig:id}} ("Figure N").
"""
import html
import re

HEADING = re.compile(r"^(#{2,3}) (.+?) \{#([a-z][a-z0-9-]*)\}\s*$")
ANY_HEADING = re.compile(r"^#{1,6}\s")
FIGURE_LINE = re.compile(r"^\{\{figure: *([a-z][a-z0-9_-]*)(?:@([a-z][a-z0-9_-]*))?\}\}$")
FILLED = re.compile(r"^\{\{(levels|check-yourself|all-numbers|timeplan)\}\}$")
CODE_LINE = re.compile(r"^\{\{code: *([A-Za-z_][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)?)\}\}$")
THINK = re.compile(r"^> Think first: (.+)$")
KNOW = re.compile(r"^> Know first: ?(.*)$")
BULLET = re.compile(r"^- (.+)$")
NUMBERED = re.compile(r"^(\d+)\. (.+)$")
FENCE = re.compile(r"^```([a-z]*)\s*$")
LANGUAGES = ("sql", "json", "text")
TWINS = ("java", "python")   # one block in each of the reader's code languages
NUMBER = re.compile(r"\{\{([a-z][a-z0-9_]*)\}\}")
FIG = re.compile(r"\{\{fig:([a-z][a-z0-9_-]*)\}\}")
LINK = re.compile(r"\[([^\]]+)\]\(([^)\s]*)\)")
PATTERN = re.compile(r"pattern:([a-z][a-z0-9-]*)")
RAW_HTML = re.compile(r"<[A-Za-z/!]")
BOLD = re.compile(r"\*\*(?=\S)(.+?)(?<=\S)\*\*")
ITALIC = re.compile(r"(?<![*\w])\*(?=\S)([^*]+?)(?<=\S)\*(?![*\w])")


def parse(text):
    """(sections, problems). A section is {level, title, id, line, blocks}; text before the first heading is a problem."""
    sections, problems = [], []
    current = None
    lines = text.split("\n")
    i = 0
    body = []

    def close():
        if current is not None:
            blocks, found = _blocks(body, current["line"])
            current["blocks"] = blocks
            problems.extend(found)

    while i < len(lines):
        line = lines[i].rstrip()
        m = HEADING.match(line)
        if m:
            close()
            current = {"level": len(m.group(1)), "title": m.group(2).strip(), "id": m.group(3), "line": i + 1}
            sections.append(current)
            body = []
        elif ANY_HEADING.match(line):
            problems.append(f"line {i + 1}: a heading is `## Title {{#id}}` or `### Title {{#id}}`: {line[:60]}")
        elif current is None:
            if line.strip():
                problems.append(f"line {i + 1}: text before the first heading")
        else:
            body.append((i + 1, lines[i]))
        i += 1
    close()
    return sections, problems


def _blocks(body, start):
    blocks, problems = [], []
    i = 0
    while i < len(body):
        n, raw = body[i]
        line = raw.rstrip()
        if not line.strip():
            i += 1
            continue
        if m := FENCE.match(line):
            lang = m.group(1)
            code, i = [], i + 1
            while i < len(body) and not body[i][1].startswith("```"):
                code.append(body[i][1])
                i += 1
            if i == len(body):
                problems.append(f"line {n}: a code block that never ends")
            if lang not in LANGUAGES + TWINS:
                problems.append(f"line {n}: a code block says its language, one of {', '.join(LANGUAGES)}")
            before = blocks[-1] if blocks else {}
            if lang == "python" and before.get("lang") == "java" and "python" not in before:
                before["python"] = "\n".join(code)
            else:
                blocks.append({"kind": "code", "lang": lang or "text", "text": "\n".join(code), "line": n})
            i += 1
            continue
        if m := THINK.match(line):
            blocks.append({"kind": "think", "text": m.group(1).strip(), "line": n})
            i += 1
            continue
        if line.startswith(">"):
            m = KNOW.match(line)
            if not m:
                problems.append(f"line {n}: a quote is `> Think first:` or `> Know first:`; no other is allowed")
            parts, i = [m.group(1) if m else line[1:].strip()], i + 1
            while i < len(body) and body[i][1].startswith(">"):
                parts.append(body[i][1][1:].strip())
                i += 1
            blocks.append({"kind": "know", "text": " ".join(p for p in parts if p), "line": n})
            continue
        if m := FIGURE_LINE.match(line.strip()):
            blocks.append({"kind": "figure", "id": m.group(1), "group": m.group(2), "line": n})
            i += 1
            continue
        if m := FILLED.match(line.strip()):
            blocks.append({"kind": m.group(1), "line": n})
            i += 1
            continue
        if m := CODE_LINE.match(line.strip()):
            blocks.append({"kind": "reference", "name": m.group(1), "line": n})
            i += 1
            continue
        if line.startswith("|"):
            rows = []
            while i < len(body) and body[i][1].strip().startswith("|"):
                rows.append([c.strip() for c in body[i][1].strip().strip("|").split("|")])
                i += 1
            if len(rows) < 2 or not all(re.fullmatch(r":?-{3,}:?", c) for c in rows[1]):
                problems.append(f"line {n}: a table has a header row, then a row of ---")
                continue
            if any(len(r) != len(rows[0]) for r in rows):
                problems.append(f"line {n}: a table's rows don't all have its header's number of cells")
            blocks.append({"kind": "table", "head": rows[0], "rows": rows[2:], "line": n})
            continue
        if BULLET.match(line) or NUMBERED.match(line):
            ordered = bool(NUMBERED.match(line))
            items = []
            while i < len(body):
                n2, raw2 = body[i]
                l2 = raw2.rstrip()
                m = (NUMBERED if ordered else BULLET).match(l2)
                if m:
                    items.append(m.group(2 if ordered else 1))
                elif l2.startswith("  ") and l2.strip() and items:
                    if BULLET.match(l2.strip()) or NUMBERED.match(l2.strip()):
                        problems.append(f"line {n2}: lists have one level")
                    items[-1] += " " + l2.strip()
                else:
                    break
                i += 1
            blocks.append({"kind": "ol" if ordered else "ul", "items": items, "line": n})
            continue
        if line.startswith(" ") and line.strip():
            problems.append(f"line {n}: an indented line outside a list")
        para = []
        while i < len(body) and body[i][1].strip() and not _starts_block(body[i][1].rstrip()):
            para.append(body[i][1].strip())
            i += 1
        if not para:   # a line no block takes
            para.append(line.strip())
            i += 1
        blocks.append({"kind": "p", "text": " ".join(para), "line": n})
    for b in blocks:
        if b.get("lang") in TWINS and "python" not in b:
            problems.append(f"line {b['line']}: code in {b['lang']} with no twin: a ```java block, then at once its ```python block")
        for t in block_texts(b):
            if RAW_HTML.search(_no_code(t)):
                problems.append(f"line {b['line']}: no HTML in solution.md: {t[:50]}")
    return blocks, problems


def _starts_block(line):
    return bool(FENCE.match(line) or line.startswith(">") or line.startswith("|") or BULLET.match(line) or NUMBERED.match(line)
                or FIGURE_LINE.match(line.strip()) or FILLED.match(line.strip()) or CODE_LINE.match(line.strip()) or HEADING.match(line))


def _no_code(text):
    return re.sub(r"`[^`]*`", "", text)


def block_texts(block):
    """The prose of a block: what a reader reads, code left out."""
    k = block["kind"]
    if k in ("p", "think", "know"):
        return [block["text"]]
    if k in ("ul", "ol"):
        return list(block["items"])
    if k == "table":
        return [c for row in [block["head"]] + block["rows"] for c in row]
    return []


def inline(text, numbers, figure_number):
    """One line of prose as HTML. numbers: {id: shown text}; figure_number(id) -> int or None. Unknown names are left as
    they are: the checks name them."""
    parts = text.split("`")
    out = []
    for k, part in enumerate(parts):
        if k % 2:
            out.append(f"<code>{html.escape(part, quote=False)}</code>")
            continue
        s = html.escape(part, quote=False)
        s = FIG.sub(lambda m: f"Figure {figure_number(m.group(1))}" if figure_number(m.group(1)) else m.group(0), s)
        s = NUMBER.sub(lambda m: html.escape(numbers[m.group(1)], quote=False) if m.group(1) in numbers else m.group(0), s)

        def link(m):
            target = PATTERN.fullmatch(m.group(2))
            if not target:
                return m.group(0)
            return f'<a class="pattern" data-pattern="{target.group(1)}" href="/patterns/{target.group(1)}">{m.group(1)}</a>'
        s = LINK.sub(link, s)
        s = BOLD.sub(r"<strong>\1</strong>", s)
        s = ITALIC.sub(r"<em>\1</em>", s)
        out.append(s)
    return "".join(out)


def plain(text, numbers=None):
    """Prose as a reader hears it: marks gone, numbers filled in when given, figures as 'Figure'."""
    s = FIG.sub("Figure 1", text)
    if numbers is not None:
        s = NUMBER.sub(lambda m: numbers.get(m.group(1), m.group(0)), s)
    s = LINK.sub(r"\1", s)
    s = s.replace("**", "").replace("`", "")
    return ITALIC.sub(r"\1", s)
