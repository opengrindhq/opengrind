"""Fails if a prompt holds a question: a name from the catalog, a proper noun, or a typed number.

    python check_prompts.py            check against the baseline: exit 1 on a new violation, or on a fixed one still listed
    python check_prompts.py --list     also print every violation with its line, and why
    python check_prompts.py --shrink   rewrite the baseline to today's violations; refused if any is new

The teacher and the interviewer must work on every question, so a static prompt holds form and never content. What counts
as content is built from the catalog on every run and never typed here. Each word goes to the first rule that claims it:

- outside-site: the pattern jobs/verify/system_design.py uses.
- cue-name: a name inside a [BOARD ...] cue that is not one of the format's own words (keys, enums and closed lists of
  formats/*.json) and is not a meta-name in capitals. A template's cue may show its grammar, never one question's names.
- name: a name the catalog gives a question (its id, title, knownAs, technique; a solution, estimate, figure, part,
  stage, parameter, table or column) written as a name. A name of several words counts in its own shape: one written
  with spaces matches with spaces, one written joined (one-pass-lowest, conns_per_gateway) only joined, since the same
  words with spaces are just words. It must be rare: held by at most RARE of all question folders and of the folders
  of its own group (dsa, sql, system-design/hld, ...), or by its own folder alone. One word counts alone only where
  only a name can stand (quoted whole, a code span, a placeholder, an address) and only if it is uncommon.
- cluster: CLUSTER or more names of one question on one line, vocabulary and the words of its tests included, when
  their shares multiplied come to at most RARE squared. Ordinary words are caught this way when together they are one
  question: prices is English, prices beside buy and sell is one problem.
- topic: a taxonomy track or topic name of two or more words, when most folders that write it are filed under it.
- proper-noun: a capitalised word that does not start a sentence or a quotation, is not part of a Title Case label,
  and that the catalog seldom writes in small letters; then every spelling of it in that file.
- grammar: in a prompt template, or a string of the code that writes the models' per-turn words (GRAMMAR_SWIFT, held to
  this rule alone), outside a [BOARD ...] cue, board grammar stated by hand: a verb of formats/cues.json followed by a
  meta-name, a [, a | or an angle-bracket placeholder (show <figure>), as a form is written; a meta-name defined (VALS are, W is); or a values or address
  rule in the sheet's own shorthand (R/C, FROM>TO, #N, N..N, a / starts the next row, a backslash escape). The session sheet
  writes all of that from the formats (formats/sheet.json session.grammar), so a hand copy can only drift from it. The
  verbs and meta-names are read from the formats on every run.
- digit: a typed number as formats/figure.json defines one (numbers.token; numbers.skip, where the format has one, is
  left out), in a template or in a format's own example. A format's description may state its limits.

A share is measured on the folders' own text: statement, learn page, every YAML file, the public examples and the SQL
schema. That is how an ordinary word that is also an id passes without a list of exceptions: a word most questions
use primes none of them.

The baseline (baseline.json) lists today's violations by file, and is compared by rule and word over all files, so
text may move between files. It only shrinks: a violation over it fails, and so does one it lists that is gone, so it
always says exactly what is left.
"""
import json, math, re, sqlite3, sys, time
from concurrent.futures import ProcessPoolExecutor
from collections import Counter, defaultdict
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
sys.path.insert(0, str(ROOT / "jobs" / "verify"))
from system_design import OUTSIDE  # noqa: E402

LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
BASELINE = HERE / "baseline.json"
PROMPTS = "mac/Sources/OpenGrindCore/Resources/Prompts"
SWIFT = ["mac/Sources/OpenGrindCore/Talker/TalkerPrompt.swift"]
# Code that writes prompt words a model reads each turn: held to the grammar rule only, since its other words are code.
GRAMMAR_SWIFT = ["mac/Sources/OpenGrindCore/Thinker/ThinkerSession.swift", "mac/Sources/OpenGrindCore/Talker/TalkerTurnState.swift",
                 "mac/Sources/OpenGrindCore/Engine/InterviewEngine+Help.swift", "mac/Sources/OpenGrindCore/Engine/InterviewEngine+Drawing.swift"]
BENCH = "mac/tools/board-bench/prompts"
FORMATS = "formats"

RARE = 0.01           # a name in at most this share of the folders belongs to a few questions
CLUSTER_SHARE = 0.10  # a name in at most this share is uncommon: it may count in a cluster, or alone as an identifier
CLUSTER = 3           # this many names of one question on one line may be that question
MIN_LETTERS = 3       # a name with fewer letters than this (i, c1, v2) can't be told from anything

# The schema's words for the fields that hold names. Their values are data. A title in figures.yaml is not
# one: it is the figure's subject in plain words ("The whole system"), and a box's title in it is a heading ("columns").
# Nor is a sketch part's name: it is the part in words a lesson points at ("who owns what"); the part's id is the name.
NAME_KEYS = {"id", "title", "name", "technique", "knownAs", "stage", "stages"}
# Words a candidate may say, and test ids and values, which name a kind of input in any question: only in a cluster.
WEAK_KEYS = {"vocabulary"}
# formats/*.json no model reads: the speech models' and the Apps frameworks' download lists hold licences, frameworks and
# upstream names, not prompt words; the links format holds the site's addresses and the apps' ids, read by code only.
NOT_READ_BY_A_MODEL = {"models.json", "stacks.json", "stacks.schema.json", "links.json"}
EXAMPLE_KEYS = {"good", "bad", "example", "examples"}  # in formats/*.json, the format's examples: held to the digit rule
WORD = re.compile(r"[A-Z]?[a-z]+|[A-Z]+(?![a-z])|[0-9]+")
CUE = re.compile(r"\[BOARD\b([^\]]*)\]")
# A cue's parts: a quoted text (a name when it is one identifier, else a label), or a bare word.
CUE_PART = re.compile(r'"([^"]*)"|(?<![\w@.{$\\-])([A-Za-z_][A-Za-z0-9_]*(?:-[A-Za-z0-9_]+)*)')
IDENTIFIER = re.compile(r"[A-Za-z_][A-Za-z0-9_]*(?:-[A-Za-z0-9_]+)*")


def words(text):
    return tuple(w.lower() for w in WORD.findall(text))


def short(key):
    """Too few letters to be told from anything: c1, v2, i."""
    return sum(len(w) for w in key if not w.isdigit()) < MIN_LETTERS


# ---- what the catalog names ---------------------------------------------------------------------------------------------

def _walk(node, key, out, path):
    if isinstance(node, dict):
        for k, v in node.items():
            _walk(v, k, out, path + (k,))
    elif isinstance(node, list):
        for v in node:
            _walk(v, key, out, path)
    elif isinstance(node, str) and (key in NAME_KEYS or key in WEAK_KEYS) and not (key == "title" and path[0] == "figures") \
            and path[:2] != ("codebase", "phases") and not (key == "name" and path[0] == "figures" and path[-3:-1] == ("sketch", "parts")):
        # A Codebase phase is named by its kind (fix, build, scale, speed-up, explain), words every such question shares.
        out.append((node, ".".join(path), key in WEAK_KEYS))


def _example_values(args, out):
    if isinstance(args, dict):
        for v in args.values():
            _example_values(v, out)
    elif isinstance(args, list):
        for v in args:
            _example_values(v, out)
    elif isinstance(args, str) and re.fullmatch(r"[A-Za-z]+", args):
        out.append((args, "tests.examples.args", True))


def table_names(sql):
    """The tables a schema makes and their columns, as the database reads them. No pattern guesses which word of a line is a
    name. A schema the database refuses gives none."""
    db = sqlite3.connect(":memory:")
    try:
        db.executescript(sql)
        tables = [name for (name,) in db.execute("SELECT name FROM sqlite_master WHERE type = 'table' ORDER BY rowid")]
        return [name for table in tables for name in [table] + [row[1] for row in db.execute(f"PRAGMA table_info({json.dumps(table)})")]]
    except sqlite3.Error:
        return []
    finally:
        db.close()


def question_folders(root):
    return sorted(p.parent for p in (root / "catalog" / "questions").rglob("question.yaml"))


def question_names(folder):
    """(name, where, weak) for every name the question's own files give, the taxonomy places it is filed under, and the
    folder's text for measuring shares."""
    out, text, tagged = [], [], set()
    for p in sorted(folder.rglob("*")):
        if not p.is_file():
            continue
        if p.suffix == ".yaml":
            raw = p.read_text()
            text.append(raw)
            data = yaml.load(raw, Loader=LOADER)
            _walk(data, None, out, (p.stem,))
            if p.name == "question.yaml":
                tagged = _tagged(data)
                out += [(part, "question.topics", False) for t in tagged for part in t if part]
        elif p.name in ("statement.md", "learn.md"):
            text.append(p.read_text())
        elif p.name == "examples.json":
            raw = p.read_text()
            text.append(raw)
            for t in json.loads(raw):
                out.append((t.get("id", ""), "tests.examples.id", True))
                _example_values(t.get("args"), out)
        elif p.name == "hidden.json":  # only the ids: a hidden test's values never reach a prompt, and they are large
            out += [(m, "tests.hidden.id", True) for m in re.findall(r'"id":\s*"([^"]+)"', p.read_text())]
        elif p.name == "schema.sql":
            raw = p.read_text()
            text.append(raw)
            out += [(name, "schema.sql", False) for name in table_names(raw)]
    return out, tagged, "\n".join(text)


def _read_folder(folder):
    names, filed, text = question_names(folder)
    written = WORD.findall(text)
    small = [w.lower() for w in written]
    return names, filed, set(small), set(written), " " + " ".join(small) + " "


def taxonomy_names(root):
    """(track, topic or None, [id, name]) for each track and topic. Categories are rooms, not questions, and stay out."""
    tax = yaml.load((root / "catalog" / "taxonomy.yaml").read_text(), Loader=LOADER)
    out = []
    for cat in tax.get("categories", []):
        for track in cat.get("tracks", []):
            out.append((track["id"], None, [track["id"], track.get("name", "")]))
            for key, name in (track.get("topics") or {}).items():
                out.append((track["id"], key, [key, name]))
    return out


def _shape(raw):
    """How a name of several words is written: with spaces (a phrase) or joined (an identifier)."""
    return "phrase" if re.search(r"\s", raw.strip()) else "joined"


def _tagged(data):
    """The taxonomy tracks and topics a question's own data puts it under, as (track, topic or None)."""
    out = set()
    if not isinstance(data, dict):
        return out
    if isinstance(data.get("track"), str):
        out.add((data["track"], None))
        if isinstance(data.get("topic"), str):   # a Codebase question names its topic
            out.add((data["track"], data["topic"]))
    topics = data.get("topics")
    if isinstance(topics, dict):
        for t in [topics.get("primary")] + list(topics.get("also") or []):
            if isinstance(t, str) and "/" in t:
                track, topic = t.split("/", 1)
                out |= {(track, None), (track, topic)}
    return out


class Catalog:
    """Every name, who owns it, how it is written, and which question folders' text holds it.

    A folder's group is the folder it sits in (dsa, sql, system-design/hld, ...): a prompt serves a room, so a name is
    rare when few questions of its own group hold it, however many of another group do."""

    def __init__(self, root):
        self.names = defaultdict(lambda: {"owners": set(), "strong": set(), "where": set(), "shapes": set(), "strong_shapes": set()})
        self.docs = []  # per folder: (group, set of small words, set of words as written, ' '-joined small words)
        self.group_of, self.size = {}, Counter()
        tagged = defaultdict(set)
        questions = root / "catalog" / "questions"
        folders = question_folders(root)
        if len(folders) < 500:
            read = [_read_folder(f) for f in folders]
        else:
            with ProcessPoolExecutor() as pool:
                read = list(pool.map(_read_folder, folders, chunksize=64))
        for folder, (names, filed, small, written, joined) in zip(folders, read):
            group = folder.parent.relative_to(questions).as_posix()
            self.group_of[folder.name] = group
            self.size[group] += 1
            for t in filed:
                tagged[t].add(len(self.docs))
            for raw, where, weak in names:
                key = words(raw)
                if not key or short(key):
                    continue
                n = self.names[key]
                n["owners"].add(folder.name)
                n["where"].add(where)
                n["shapes"].add(_shape(raw))
                if not weak:
                    n["strong"].add(folder.name)
                    n["strong_shapes"].add(_shape(raw))
            self.docs.append((group, small, written, joined))
        self.topics = {}  # a taxonomy name of two or more words -> the folders filed under it
        for track, topic, raws in taxonomy_names(root):
            for raw in raws:
                key = words(raw)
                if len(key) > 1:
                    self.topics.setdefault(key, set()).update(tagged[(track, topic)])
                    self.names[key]["where"].add("taxonomy")
                    self.names[key]["shapes"].add(_shape(raw))
                    self.names[key]["strong_shapes"].add(_shape(raw))
        self.longest = max(len(k) for k in self.names)
        self.first = {k[0] for k in self.names}
        self.posting = defaultdict(set)  # a small word -> the folders whose text holds it
        for i, (_, small, _, _) in enumerate(self.docs):
            for w in small:
                self.posting[w].add(i)
        self._held = {}

    def held(self, key):
        """The positions of the folders whose text holds these words in this order."""
        if key not in self._held:
            needle = " " + " ".join(key) + " "
            have = set.intersection(*(self.posting.get(w, set()) for w in key))
            self._held[key] = have if len(key) == 1 else {i for i in have if needle in self.docs[i][3]}
        return self._held[key]

    def held_by_group(self, key):
        k = (None, "groups", key)  # None: no word key starts with it
        if k not in self._held:
            self._held[k] = Counter(self.docs[i][0] for i in self.held(key))
        return self._held[k]

    def share_in(self, key, group):
        """The share in the group, or in the whole catalog if that is larger: a word common anywhere is English."""
        return max(self.held_by_group(key)[group] / max(1, self.size[group]), len(self.held(key)) / max(1, len(self.docs)))

    def rare(self, key):
        """Held by few folders: at most RARE of the catalog and of each group with a question naming it, or one folder."""
        groups = {self.group_of[q] for q in self.names[key]["strong"]}
        held = self.held_by_group(key)
        return (bool(groups) and len(self.held(key)) <= max(1, RARE * len(self.docs))
                and all(held[g] <= max(1, RARE * self.size[g]) for g in groups))

    def named_few(self, key):
        """A word written as an identifier is a name, not English, so it needs only to be uncommon: at most CLUSTER_SHARE."""
        return all(self.share_in(key, self.group_of[q]) <= CLUSTER_SHARE for q in self.names[key]["strong"])

    def topic(self, key):
        """A taxonomy name is the name of a topic when most folders that write it are filed under that topic."""
        held = self.held(key)
        return bool(held) and len(held & self.topics[key]) * 2 >= len(held)

    def written_small(self, word):
        """The share of question folders that write this word in small letters."""
        k = (None, "small", word)
        if k not in self._held:
            self._held[k] = sum(1 for _, _, written, _ in self.docs if word in written) / max(1, len(self.docs))
        return self._held[k]


# ---- the format's own words ---------------------------------------------------------------------------------------------

def format_vocabulary(root):
    """Every key in formats/*.json, every one-word value in a list or an enum, and the literal words of the cue patterns."""
    vocab = set()

    def walk(node, in_list=False, key=None):
        if isinstance(node, dict):
            for k, v in node.items():
                vocab.update(words(k))
                walk(v, k in ("enum",), k)
        elif isinstance(node, list):
            for v in node:
                walk(v, True, key)
        elif isinstance(node, str):
            if (in_list or key == "const") and re.fullmatch(r"[A-Za-z][A-Za-z0-9_-]*", node):
                vocab.update(words(node))
            if key == "pattern":
                vocab.update(w.lower() for w in re.findall(r"[a-z]+", re.sub(r"<[^>]*>|\(\?[:!=<]+|\\.", " ", node)))
    for p in sorted((root / FORMATS).glob("*.json")):
        walk(json.loads(p.read_text()))
    return vocab


def number_rule(root):
    """What a typed number is: formats/figure.json's numbers.token. numbers.skip is what is never read as one, where the
    format names any; without it nothing is left out. A format with no token stops the check. A cruder rule taken in
    silence would change what the baseline counts, and nobody would see why."""
    numbers = json.loads((root / FORMATS / "figure.json").read_text())["numbers"]
    return re.compile(numbers["token"]), re.compile(numbers.get("skip", r"(?!)"))


def grammar_rule(root):
    """What board grammar stated by hand looks like (the grammar rule): patterns built from formats/cues.json's verbs and
    formats/sheet.json's meta-names, each with why. The meta-names are those the sheet explains, and P and CUE, which older
    templates used. A bracket that holds a control tag ([END]) is no option of a form."""
    cues = json.loads((root / FORMATS / "cues.json").read_text())
    path = root / FORMATS / "sheet.json"
    sheet = json.loads(path.read_text()) if path.exists() else {}
    verbs = "|".join(sorted(cues.get("verbs") or {}, key=len, reverse=True))
    metas = sorted(set((sheet.get("session", {}).get("means") or {})) | {"P", "CUE"}, key=len, reverse=True)
    meta = "|".join(metas)
    return [
        (re.compile(rf"\b(?:{verbs}) (?:\[(?![A-Z_]+\])|\||<[a-z]|(?:{meta})\b)"), "a verb's form written by hand; the sheet's grammar writes it"),
        (re.compile(rf"\b(?:{meta}) (?:is|are|stands for)\b"), "a meta-name defined by hand; the sheet's grammar defines it"),
        (re.compile(r"\bR/C\b|\bFROM>TO\b|(?<![\w#])#N\b|\bN\.\.N\b|\ba / starts\b|\\x[0-9a-f]{2}"),
         "an address or values rule written by hand; the sheet's grammar states it"),
    ] if verbs else []


# ---- the texts to check -------------------------------------------------------------------------------------------------

class Piece:
    """One text to check: its file, its first line, and whether the digit rule applies."""

    def __init__(self, file, line, text, template, only=None):
        self.file, self.line, self.text, self.template, self.only = file, line, text, template, only

    def line_of(self, pos):
        return self.line + self.text.count("\n", 0, pos)


def _blank(text, pattern):
    return pattern.sub(lambda m: " " * len(m.group(0)), text)


def swift_literals(source):
    """(line, text) of each string literal, with each interpolation blanked: it is a slot. Comments are skipped."""
    out, i, n, line = [], 0, len(source), 1
    while i < n:
        if source.startswith("//", i):
            j = source.find("\n", i)
            i = n if j < 0 else j
            continue
        if source.startswith("/*", i):
            j = source.find("*/", i)
            j = n if j < 0 else j + 2
            line += source.count("\n", i, j)
            i = j
            continue
        if source[i] != '"':
            line += source[i] == "\n"
            i += 1
            continue
        multi = source.startswith('"""', i)
        i += 3 if multi else 1
        start, buf = line, []
        while i < n:
            if source.startswith("\\(", i):
                depth, i = 1, i + 2
                while i < n and depth:
                    depth += {"(": 1, ")": -1}.get(source[i], 0)
                    line += source[i] == "\n"
                    i += 1
                buf.append(" ")
            elif source[i] == "\\" and i + 1 < n:
                buf.append(" " if source[i + 1] in "nt" else source[i + 1])
                i += 2
            elif multi and source.startswith('"""', i):
                i += 3
                break
            elif not multi and source[i] in '"\n':
                i += 1
                break
            else:
                line += source[i] == "\n"
                buf.append(source[i])
                i += 1
        out.append((start, "".join(buf)))
    return out


def pieces(root):
    out = []
    upper_slot = re.compile(r"\{\{[A-Z][A-Z0-9_]*\}\}")
    format_slot = re.compile(r"(?<!\{)\{[a-z_]+\}(?!\})")
    for folder, slot in ((PROMPTS, upper_slot), (BENCH, format_slot)):
        for p in sorted((root / folder).glob("*")):
            if p.is_file():
                out.append(Piece(p.relative_to(root).as_posix(), 1, _blank(p.read_text(), slot), True))
    for rel in SWIFT + GRAMMAR_SWIFT:
        if (root / rel).exists():
            for line, text in swift_literals((root / rel).read_text()):
                if re.search(r"\s", text.strip()):  # a key or a lone word is code; a literal with spaces is prompt text
                    out.append(Piece(rel, line, text, True, None if rel in SWIFT else {"grammar"}))
    for p in sorted((root / FORMATS).glob("*.json")):
        if p.name in NOT_READ_BY_A_MODEL:
            continue
        raw = p.read_text()
        lines = raw.split("\n")

        def walk(node, path):
            if isinstance(node, dict):
                for k, v in node.items():
                    walk(v, path + (k,))
            elif isinstance(node, list):
                for v in node:
                    walk(v, path)
            elif isinstance(node, str) and re.search(r"\s", node):
                probe = json.dumps(node, ensure_ascii=False)[1:41]
                at = next((i + 1 for i, l in enumerate(lines) if probe in l), 1)
                out.append(Piece(p.relative_to(root).as_posix(), at, node, any(k in EXAMPLE_KEYS for k in path)))
        walk(json.loads(raw), ())
    return out


# ---- the rules ----------------------------------------------------------------------------------------------------------

def _sentence_start(text, pos):
    before = re.sub(r"(?:\[[A-Z_]+[^\]]*\][ \t]*)+$", "", text[:pos]).rstrip(" \t*_#>([{")
    if before.endswith(('"', "“", "'", "‘", "`")):
        return True  # a quotation starts with a capital
    before = re.sub(r"(?:^|\n)\s*(?:[-*+]|\d+[.)])$", "\n", before)
    return not before.strip(" \t") or before[-1] in "\n.!?:;—"


def _lines(text):
    """Start and end of each line: in a prompt a line is one rule, one list item or one turn of an example."""
    out, start = [], 0
    for m in re.finditer(r"\n", text):
        out.append((start, m.start()))
        start = m.end()
    return out + [(start, len(text))]


def _as_name(text, a, b):
    """True when the word stands where only a name can: the whole of a quoted text or a code span, inside a placeholder,
    or reached by a path or an address (in.prices, prices:2, prices[0])."""
    before = text[a - 1] if a > 0 else " "
    after, then = (text[b:b + 2] + "  ")[:2]
    if before in "\"'`" and after == before:
        return True
    return before in ".{@$" or after in "}[" or (after == ":" and (then.isalnum() or then in "@{"))


def _matches(text, catalog):
    """(start, end, key, joined) for every catalog name in the text, longest first at each place."""
    toks = [(m.start(), m.end()) for m in WORD.finditer(text)]
    small = [text[a:b].lower() for a, b in toks]
    gaps = [text[toks[j][1]:toks[j + 1][0]] for j in range(len(toks) - 1)]
    run = [1] * len(toks)  # how many words from here on are joined by nothing but spaces, - or _
    for j in range(len(toks) - 2, -1, -1):
        if re.fullmatch(r"[ \t\-_]*", gaps[j]):
            run[j] = run[j + 1] + 1
    out = []
    for i in range(len(toks)):
        if small[i] not in catalog.first:
            continue
        for n in range(min(catalog.longest, run[i]), 0, -1):
            key = tuple(small[i:i + n])
            if key in catalog.names:
                joined = all(re.fullmatch(r"[\-_]*", g) for g in gaps[i:i + n - 1])
                out.append((toks[i][0], toks[i + n - 1][1], key, joined))
    return out


def violations(root, catalog=None, vocab=None):
    """Every violation as (file, line, rule, term, why)."""
    catalog = catalog or Catalog(root)
    vocab = format_vocabulary(root) if vocab is None else vocab
    number, skip = number_rule(root)
    grammar = grammar_rule(root)
    found = []
    for piece in pieces(root):
        text, file = piece.text, piece.file
        taken = []

        def free(a, b):
            return all(b <= x or a >= y for x, y in taken)

        def add(a, b, rule, term, why):
            taken.append((a, b))
            found.append((file, piece.line_of(a), rule, term, why))

        if piece.only is not None:   # held to the grammar rule alone
            for pattern, why in grammar:
                for m in pattern.finditer(CUE.sub(lambda m: " " * len(m.group(0)), text)):
                    add(m.start(), m.end(), "grammar", m.group(0), why)
            continue
        for a, b, site in _outside(text):
            add(a, b, "outside-site", site, "names an outside site")
        for cue in CUE.finditer(text):
            for m in CUE_PART.finditer(cue.group(1)):
                g = 1 if m.group(1) is not None else 2
                name, a = m.group(g), cue.start(1) + m.start(g)
                if not IDENTIFIER.fullmatch(name):
                    continue  # a label of several words: the other rules read it
                key = words(name)
                if name.isupper() or short(key) or all(w in vocab for w in key) or not free(a, a + len(name)):
                    continue
                add(a, a + len(name), "cue-name", name.lower(), "a name in a cue; a template's cue holds only the format's words and meta-names")

        def fits(key, joined, shapes="shapes"):
            """A joined name matches only joined words; a name with spaces matches either."""
            return len(key) == 1 or joined or "phrase" in catalog.names[key][shapes]

        hits = [h for h in _matches(text, catalog) if fits(h[2], h[3]) and not (len(h[2]) == 1 and h[2][0] in vocab)]
        for a, b, key, joined in hits:
            info = catalog.names[key]
            if not free(a, b) or not fits(key, joined, "strong_shapes") or text[a:b].isupper():
                continue
            if key in catalog.topics and catalog.topic(key):
                add(a, b, "topic", " ".join(key), "a taxonomy track or topic")
            elif info["strong"] and (catalog.rare(key) if len(key) > 1 else _as_name(text, a, b) and catalog.named_few(key)):
                owners = sorted(info["strong"])
                more = f" and {len(owners) - 1} more" if len(owners) > 1 else ""
                add(a, b, "name", " ".join(key), f"{', '.join(sorted(info['where']))} of {owners[0]}{more}")
        for pa, pb in _lines(text):
            by_owner = defaultdict(lambda: defaultdict(list))
            for a, b, key, _ in hits:
                if pa <= a < pb:
                    for q in catalog.names[key]["owners"]:
                        by_owner[q][key].append((a, b))
            for q, keys in sorted(by_owner.items()):
                shares = {}  # one share per word, singular and plural taken as one
                for key in keys:
                    share = catalog.share_in(key, catalog.group_of[q])
                    if share <= CLUSTER_SHARE:
                        stem = key[:-1] + (re.sub(r"e$", "", re.sub(r"s$", "", key[-1])),)
                        shares[stem] = min(share, shares.get(stem, 1))
                if len(shares) >= CLUSTER and math.prod(shares.values()) <= RARE ** 2:
                    for key, spans in keys.items():
                        for a, b in spans:
                            if free(a, b) and catalog.share_in(key, catalog.group_of[q]) <= CLUSTER_SHARE:
                                add(a, b, "cluster", " ".join(key), f"one of {len(shares)} names of {q} in one line")
        nouns = set()
        plain = list(re.finditer(r"[A-Za-z0-9]+", text))
        for i, m in enumerate(plain):
            w, a = m.group(0), m.start()
            if not re.fullmatch(r"[A-Z][a-z]+", w) or w.lower() in vocab or _sentence_start(text, a):
                continue
            if catalog.written_small(w.lower()) >= RARE or not free(a, m.end()):
                continue
            # In a Title Case label (Strong Hire, Problem Solving) a word beside it is a common word with a capital.
            beside = [plain[j] for j in (i - 1, i + 1) if 0 <= j < len(plain)]
            if any(text[min(x.end(), m.end()):max(x.start(), m.start())] == " " and re.fullmatch(r"[A-Z][a-z]+", x.group(0))
                   and catalog.written_small(x.group(0).lower()) >= RARE for x in beside):
                continue
            nouns.add(w.lower())
        for m in plain:
            if m.group(0).lower() in nouns and free(m.start(), m.end()):
                add(m.start(), m.end(), "proper-noun", m.group(0).lower(), "a proper noun that is not a slot")
        if piece.file.startswith(PROMPTS + "/") or piece.file in SWIFT:
            bare = CUE.sub(lambda m: " " * len(m.group(0)), text)   # a cue may show the grammar; the words around it may not
            for pattern, why in grammar:
                for m in pattern.finditer(bare):
                    if free(m.start(), m.end()):
                        add(m.start(), m.end(), "grammar", m.group(0), why)
        if piece.template:
            for m in number.finditer(_blank(text, skip)):
                if m.group(0).strip() and free(m.start(), m.end()):
                    found.append((file, piece.line_of(m.start()), "digit", m.group(0), "a typed number in a static template"))
    return found


def _outside(text):
    out, pos = [], 0
    while pos < len(text):
        m = OUTSIDE.search(text[pos:])
        if not m:
            break
        out.append((pos + m.start(), pos + m.end(), m.group(0).lower()))
        pos += max(m.end(), 1)
    return out


# ---- the baseline -------------------------------------------------------------------------------------------------------

def tally(found):
    out = defaultdict(Counter)
    for file, _, rule, term, _ in found:
        out[file][f"{rule}: {term}"] += 1
    return {f: dict(sorted(c.items())) for f, c in sorted(out.items())}


def compare(now, base):
    """(new, gone) by rule and word over all files: what is over the baseline, and what it lists that is gone. Text that
    moves from one file to another (prompt text leaving Swift for a resource) is neither."""
    def totals(by_file):
        out = Counter()
        for counts in by_file.values():
            out.update(counts)
        return out
    a, b = totals(now), totals(base)
    new = [f"{key} ({a[key]}, baseline {b[key]})" for key in sorted(a) if a[key] > b[key]]
    gone = [f"{key} ({a[key]}, baseline {b[key]})" for key in sorted(b) if a[key] < b[key]]
    return new, gone


def main(argv):
    started = time.time()
    found = violations(ROOT)
    now = tally(found)
    if "--list" in argv:
        for file, line, rule, term, why in sorted(found, key=lambda f: (f[0], f[1])):
            print(f"{file}:{line}: {rule}: {term}  ({why})")
    base = json.loads(BASELINE.read_text()) if BASELINE.exists() else None
    new, gone = compare(now, base or {})
    total = sum(sum(c.values()) for c in now.values())
    if "--shrink" in argv:
        if base is not None and new:
            print("Not written: the baseline only shrinks, and these are new:\n  " + "\n  ".join(new))
            return 1
        BASELINE.write_text(json.dumps(now, indent=1, ensure_ascii=False) + "\n")
        print(f"baseline written: {total} violations")
        return 0
    if new:
        print("A prompt holds a question. New since the baseline:\n  " + "\n  ".join(new))
        print("Run jobs/check-prompts/check_prompts.py --list to see where. Make it a slot, or take it out.")
    if gone:
        print("Fixed, but still in jobs/check-prompts/baseline.json. Run check_prompts.py --shrink:\n  " + "\n  ".join(gone))
    if new or gone:
        return 1
    print(f"prompt rule ok ({total} known violations left, {time.time() - started:.1f}s)")
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
