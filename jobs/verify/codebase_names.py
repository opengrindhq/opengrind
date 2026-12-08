"""The names a Codebase question's text uses, in each language (note of 27 Nov 2026).

A question's texts (statement, briefs, explain questions and keys, bugs, dossier, chapter) are written once. Every file or
method a person reads in them is a marker, `{{file:key}}`, `{{path:key}}`, `{{id:snake_name}}` or `{{sig:method}}`, which the
app fills in for the language of the room from the question's `names` (catalog/schema/codebase.schema.json). This file is the
author-time twin of `CodebaseNames` in the app: `render` fills a text, and `unknown` finds what a filled text names that the
language's project doesn't have, so a name can't stay in Python's form, or unfilled, in Java, C++ or JavaScript.
"""
import re

EXTENSION = {"python": "py", "cpp": "hpp", "javascript": "js"}
LANGUAGES = ("python", "java", "cpp", "javascript")
MARKER = re.compile(r"\{\{(file|path|id|sig):([A-Za-z0-9_./-]+)\}\}")
FILE = re.compile(r"(?<![\w./-])((?:[A-Za-z0-9_-]+/)*[A-Za-z0-9_-]+\.(?:py|java|hpp|cpp|js|ts|h))\b")
WORD = re.compile(r"[A-Za-z_][A-Za-z0-9_]*")
# A member written after a class (`SpanTree.link`) or called on something (`.get(`) is a name however plain it looks.
MEMBER = re.compile(r"\b[A-Z][A-Za-z0-9_]*\.([A-Za-z_][A-Za-z0-9_]*)\b")
CALL = re.compile(r"(?<![\w)\]])\.([A-Za-z_][A-Za-z0-9_]*)\(")
# Words that look like names and aren't the project's: the languages' own names.
PLAIN = {"JavaScript", "TypeScript", "OpenGrind", "GitHub"}


def page_names(b):
    """`names` as the page and the held-back file carry it: the blueprint's names and, for `{{sig:…}}`, each method's parameters."""
    return {**b["names"], "calls": {m["name"]: [p["name"] for p in m["params"]] for m in b["signature"]["methods"]}}


def camel(name):
    parts = [p for p in name.split("_") if p]
    return name if not parts else parts[0] + "".join(p[:1].upper() + p[1:] for p in parts[1:])


def identifier(key, lang, names):
    """`key` (snake_case) as the language writes it: Python as it is, the others in camelCase, unless `names.ids` says otherwise."""
    return ((names or {}).get("ids", {}).get(key) or {}).get(lang) or (key if lang == "python" else camel(key))


def path_of(key, lang, names):
    """The project path of file `key` in `lang`: its own entry, else <folder>/<key>.<ext> (Java names each file)."""
    entry = ((names or {}).get("files") or {}).get(key)
    if isinstance(entry, str):
        entry = {"java": entry}
    found = (entry or {}).get(lang)
    if found:
        return found
    folder = (names or {}).get("folder")
    return f"{folder + '/' if folder else ''}{key}.{EXTENSION[lang]}" if lang in EXTENSION else None


def render(text, names, lang, methods):
    """`text` with every marker filled for `lang`; a marker with no entry stays as written. `methods` is the signature's list."""
    by_name = {m["name"]: m for m in methods or []}

    def fill(m):
        kind, key = m.groups()
        if kind in ("file", "path"):
            path = path_of(key, lang, names)
            return m.group(0) if path is None else (path if kind == "path" else path.rsplit("/", 1)[-1])
        if kind == "id":
            return identifier(key, lang, names)
        method = by_name.get(key)
        if method is None:
            return m.group(0)
        return f"{identifier(key, lang, names)}({', '.join(identifier(p['name'], lang, names) for p in method['params'])})"

    return MARKER.sub(fill, text)


def looks_like_a_name(word):
    inner = word.strip("_")
    return "_" in inner or bool(re.search(r"[a-z0-9][A-Z]", inner)) or (inner[:1].isupper() and bool(re.search(r"[a-z]", inner)) and bool(re.search(r"[A-Z]", inner[1:])))


def project_vocabulary(files):
    """(paths, base names, every word) of one language's project files, `files` being {path: text}."""
    words = set()
    for text in files.values():
        words.update(WORD.findall(text))
    return set(files), {p.rsplit("/", 1)[-1] for p in files}, words


def unknown(text, files):
    """What `text` (already filled) names that isn't in the project: a file that isn't one of its files, or a name that
    is written like code (snake_case, camelCase, PascalCase) and appears in none of its files. `files` is {path: text}."""
    paths, bases, words = project_vocabulary(files)
    out = []
    for m in FILE.finditer(text):
        name = m.group(1)
        if (name not in paths) if "/" in name else (name not in bases):
            out.append(name)
    stripped = FILE.sub(" ", text)
    for word in WORD.findall(stripped):
        if looks_like_a_name(word) and word not in words and word not in PLAIN:
            out.append(word)
    for member in MEMBER.findall(stripped) + CALL.findall(stripped):
        if member not in words:
            out.append(member)
    return sorted(set(out))


def leftovers(text):
    """Markers still in a filled text."""
    return sorted(set(re.findall(r"\{\{(?:file|path|id|sig):[^}]*\}\}", text)))


# The words the interviewer's voice holds back are matched as written, in every spelling a name has; nobody reads them as text.
SKIPPED = {"neverReveal"}


def strings(value, where=""):
    """Every string of a loaded YAML or JSON value, with where it is."""
    if isinstance(value, str):
        yield where, value
    elif isinstance(value, dict):
        for k, v in value.items():
            if k in SKIPPED:
                continue
            yield from strings(v, f"{where}.{k}" if where else str(k))
    elif isinstance(value, list):
        for i, v in enumerate(value):
            yield from strings(v, f"{where}[{i}]")
