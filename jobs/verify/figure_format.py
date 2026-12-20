"""The figure format's rules as code.

formats/figure.schema.json fixes the shape of a figure, formats/figure.json the rules a schema can't say, formats/types.json how
a value of each type is read, formats/cues.json what the voice may write, and formats/trace.schema.json a recorded run. This
module is the reference reading of all five: whether a figure may be stored or shown, whether a cue is a cue, what a session
may do, and what a figure bound to a run shows at a step. jobs/verify/formats.py runs it on the examples, with a broken case
for every rule. Nothing here draws: the three refusals that need a drawing (too-big, overlap, clipped) belong to the engine.

A problem is (code, at, message): a refusal code from figure.json, a path into the figure, and a sentence for whoever made it.
"""
import ast, copy, itertools, json, math, re, unicodedata
from decimal import Decimal
from pathlib import Path

import jsonschema

F = Path(__file__).resolve().parents[2] / "formats"
SCHEMA = json.loads((F / "figure.schema.json").read_text())
TRACE = json.loads((F / "trace.schema.json").read_text())
RULES = json.loads((F / "figure.json").read_text())
CUES = json.loads((F / "cues.json").read_text())
TYPES = json.loads((F / "types.json").read_text())
FORMAT = 1
FORMS = SCHEMA["$defs"]["figure"]["properties"]["form"]["enum"]
ROOMS = ("page", "lesson", "interview")   # where a limit applies; a debrief and a help session take a lesson's
PLACEHOLDER = re.compile(RULES["placeholders"]["pattern"])
BRACES = re.compile(r"\{\{([^{}]*)\}\}")
NUMBER = re.compile(RULES["numbers"]["token"])
NEVER_TEXT = re.compile(r"[\x00-\x1f\x7f]|://|www\.", re.I)
# Texts a figure shows or says, by field name. `rows`, `columns` and `cells` count as lists of texts.
INK = {"title", "caption", "alt", "use", "label", "text", "sub", "then", "value", "edge", "hover", "note", "detail", "key", "ref", "lead", "many"}
HOLDERS = RULES["builder"]["holders"]
TAKES = {field: holders for field, holders in RULES["builder"]["takes"].items() if field != "about"}
NEEDS = {field: other for field, other in RULES["builder"]["needs"].items() if field != "about"}
GENERAL = RULES["limits"]["general"]
VALUE_FIELDS = ("number", "text", "date", "numbers", "texts", "dates")   # what an entry of a drawer's given may hold: one of them
STEP = r'\$?\w+|\[-?\d+\]|\["[^"\]]*"\]|\[[A-Za-z_]\w*\]|\[\.(?:\$at)?\]'   # one step of a path


def expand(pattern, tokens):
    """A pattern with <token> names filled in, however deep they nest."""
    for _ in range(8):
        pattern, n = re.subn(r"<([a-z]+)>", lambda m: tokens[m.group(1)], pattern)
        if not n:
            return pattern
    raise ValueError(f"tokens nest too deep in {pattern}")


TOKENS = {**RULES["address"]["tokens"], **CUES["tokens"], "num": RULES["sketch"]["num"]}
ADDRESS = re.compile(expand("<address>", TOKENS))
STORED = re.compile(expand(RULES["address"]["stored"], TOKENS))
PLACE = re.compile(expand("<place>", TOKENS))   # a placeholder in a stored address, with its sum
SCOPED = re.compile(r"(out|in|run|was|given)\b")
JOINED = re.compile(r"\}\}[0-9.,]*\{\{")   # placeholders.joined: two that read as one number
AN_ADDRESS = re.compile(r"(?:^|\.)marks\[\d+\]\.(?:at\[\d+\]|to)$")   # where an address is written, which is not a text
GIVEN_REF = re.compile(r"given\.([A-Za-z_]\w*)(?:\[(-?[0-9]+)\])?(.*)$")
LOOKUP = re.compile(r"\[([A-Za-z_]\w*)\]")
STRETCH = re.compile(r"x=(\{\{[^{}]+\}\})\.\.(\{\{[^{}]+\}\})")   # a stretch of an axis with no sums
VERBS = {verb: re.compile(expand(spec["pattern"], TOKENS)) for verb, spec in CUES["verbs"].items()}
WRAPPER = re.compile(CUES["tag"]["wrapper"])
def typed_words(pattern):
    """A verb's pattern with its words caught as WORDS (formats/cues.json tag.words): its first <lines> or <words>."""
    at = min((i for i in (pattern.find("<lines>"), pattern.find("<words>")) if i >= 0), default=-1)
    if at < 0:
        return pattern
    end = pattern.index(">", at) + 1
    return pattern[:at] + "(?P<WORDS>" + pattern[at:end] + ")" + pattern[end:]


# The verbs whose words may not hold a typed number, with their own words caught: the verb's top-level <lines> or <words>,
# before the address tokens (which hold words of their own) are filled in.
WORDS_OF = {verb: re.compile(expand(typed_words(CUES["verbs"][verb]["pattern"]), TOKENS)) for verb in CUES["tag"]["typed"]}
ESCAPE = re.compile(r"\\x([0-9A-Fa-f]{2})")
VIEW_PART = "(?: as <view>)?"   # how a verb's pattern takes a view; the same cue with this left out names no view
NO_VIEW = {verb: re.compile(expand(spec["pattern"].replace(VIEW_PART, ""), TOKENS)) for verb, spec in CUES["verbs"].items() if VIEW_PART in spec["pattern"]}
# Words in double quotes of any length (formats/cues.json tag.checks too-long): the words and request tokens with their upper bounds
# taken off, so a cue whose only fault is quoted words longer than the token allows is read on and refused as too-long, with the
# limit and the length.
BOUNDS = {name: tuple(int(n) for n in re.search(r"\{([0-9]+),([0-9]+)\}", TOKENS[name]).groups()) for name in ("words", "request")}
WORDS_LEAST, WORDS_MOST = BOUNDS["words"]
LOOSE_TOKENS = {**TOKENS, **{name: TOKENS[name].replace("{%d,%d}" % b, "{%d,}" % b[0]) for name, b in BOUNDS.items()}}
LOOSE = {verb: re.compile(expand(spec["pattern"], LOOSE_TOKENS)) for verb, spec in CUES["verbs"].items()}
LOOSE_WORDS_OF = {verb: re.compile(expand(typed_words(CUES["verbs"][verb]["pattern"]), LOOSE_TOKENS)) for verb in CUES["tag"]["typed"]}
LOOSE_NO_VIEW = {verb: re.compile(expand(spec["pattern"].replace(VIEW_PART, ""), LOOSE_TOKENS)) for verb, spec in CUES["verbs"].items() if VIEW_PART in spec["pattern"]}
QUOTED = re.compile(r'"([^"]*)"')
SHAPES = {shape: re.compile(expand(pattern, TOKENS)) for shape, pattern in RULES["sketch"]["shapes"].items()}
LIMITS = {limit["id"]: limit for limit in RULES["limits"]["list"]}
KEPT = set(RULES["identity"]["kept"])
MOST_PARTS = GENERAL["list"]   # no list of a figure holds more, so a from that makes more is refused, not cut short
ITEM_PLACES = ("$at", "$key", "$call", "$out", "$kids", "$by")   # the places of an item that the engine gives it (figure.json, placeholders.scopes.item)
ANY = {"k": "any"}


def sub_schema(name):
    return jsonschema.Draft202012Validator({"$ref": f"#/$defs/{name}", "$defs": SCHEMA["$defs"]})


def key_of(text):
    """How words are compared: figure.json, address.wordsMatch. The space character only, so every platform folds alike."""
    return re.sub(r" +", " ", re.sub(r"[-_]", " ", text.lower())).strip(" ")


def whole_word(words, text):
    """Whether folded words stand in a folded text as whole words: no letter or digit (Unicode L or N) on either side."""
    return re.search(rf"(?<![^\W_]){re.escape(words)}(?![^\W_])", text) is not None


def mark_id(text):
    """A mark's id from its text: figure.json, identity.markId."""
    s = re.sub(r"[^a-z0-9]+", "-", BRACES.sub("", text).lower()).strip("-")
    if not s or s[0].isdigit() or s in KEPT:
        s = "m-" + s
    return s[:RULES["limits"]["names"]["id"]].rstrip("-")


def typed_numbers(text):
    """The numbers typed in a text, by the one shape rule (figure.json, numbers.tokens): outside every placeholder, a run that starts with a digit."""
    return NUMBER.findall(BRACES.sub(" ", text))


def digits_in(text):
    """The characters Unicode files as numbers, outside every placeholder: what a drawer's text may not hold (numbers.drawer)."""
    return [ch for ch in BRACES.sub(" ", text) if unicodedata.category(ch)[0] == "N"]


VALUES = CUES["reading"]["forms"]
LETTERS = re.compile(r"[A-Za-z]+")


def _listed(table, word):
    """A word of a table of reading.forms (scale or time): as written, in any case for an entry of small letters, and a word
    ending in s that is not listed without its s."""
    tries = [word] + ([word[:-1]] if len(word) > 1 and word.endswith("s") else [])
    for w in tries:
        if w in table:
            return table[w]
        low = w.lower()
        if low in table and re.fullmatch(r"[a-z]+", low):
            return table[low]
    return None


def _word_after(text, end):
    """The word right after a number that ends at end: at once or after one space, the longest run of the letters a to z."""
    rest = text[end:]
    if rest.startswith(" "):
        rest = rest[1:]
    m = LETTERS.match(rest)
    return m.group(0) if m else None


def _digits_value(literal):
    """A number in digits as reading.forms digits reads it: its digits by value, commas out; None when that is no number."""
    plain = "".join(str(unicodedata.digit(ch)) if unicodedata.category(ch) == "Nd" else ch for ch in literal).replace(",", "")
    return float(plain) if re.fullmatch(r"[0-9]+(?:\.[0-9]+)?", plain) else None


def number_values(text):
    """The numbers in digits of a text, outside every placeholder, each as (literal, values, of time): values is the set it may
    have (reading.forms digits and after), of time the seconds of a unit of time after it, or None."""
    plain = BRACES.sub(" ", text)
    out = []
    for m in NUMBER.finditer(plain):
        base = _digits_value(m.group(0))
        word = _word_after(plain, m.end())
        factors = _listed(VALUES["scale"], word) if word else None
        values = set() if base is None else {base * f for f in factors} if factors else {base}
        out.append((m.group(0), values, _listed(VALUES["time"], word) if word and base is not None else None, base))
    return out


def spelt_values(text):
    """The numbers spelt in English in a text (reading.forms spelt)."""
    words, large, hundred = VALUES["words"], VALUES["large"], VALUES["hundred"]
    text = text.lower()
    runs = list(LETTERS.finditer(text))
    out = []
    i = 0
    while i < len(runs):
        w = runs[i].group(0)
        joined = lambda a, b: text[runs[a].end():runs[b].start()] in (" ", "-")
        starts = w in words or w == "hundred" or w in large or (w == "a" and i + 1 < len(runs) and joined(i, i + 1) and (runs[i + 1].group(0) == "hundred" or runs[i + 1].group(0) in large))
        if not starts:
            i += 1
            continue
        total, part, j = 0, 0, i

        def fraction(at):
            """(the run after it, the part with it) for a fraction at run at, right after a word of words, or None."""
            if at == i or runs[at - 1].group(0) not in words:
                return None
            if runs[at].group(0) == "point":
                figures, k = "", at + 1
                while k < len(runs) and joined(k - 1, k) and words.get(runs[k].group(0), 10) < 10:
                    figures += str(words[runs[k].group(0)])
                    k += 1
                return (k, part + float("0." + figures)) if figures else None
            if runs[at].group(0) == "and" and at + 2 < len(runs) and joined(at, at + 1) and joined(at + 1, at + 2) \
                    and runs[at + 1].group(0) == "a" and runs[at + 2].group(0) == "half":
                return at + 3, part + 0.5
            return None
        while j < len(runs):
            w = runs[j].group(0)
            if j > i and not joined(j - 1, j):
                break
            if w in words:
                v = words[w]
                r = part % 100
                if r == 0 or (r % 10 == 0 and r >= 20 and v < 10):
                    part += v
                else:
                    break
            elif w == "hundred":
                part = part * hundred if part else hundred
            elif w in large:
                total += part * large[w] if part else large[w]
                part = 0
            elif w == "a" and j == i:
                pass
            elif w == "and" and j + 1 < len(runs) and joined(j, j + 1) and (runs[j + 1].group(0) in words or runs[j + 1].group(0) == "hundred" or runs[j + 1].group(0) in large):
                pass
            elif fraction(j):
                # point and its figures, or and a half: a fraction of the part, after which only a large word goes on.
                j, part = fraction(j)
                if j < len(runs) and joined(j - 1, j) and runs[j].group(0) in large:
                    total += part * large[runs[j].group(0)]
                    part = 0
                    j += 1
                break
            else:
                break
            j += 1
        out.append(float(total + part))
        i = max(j, i + 1)
    return out


def given_values(texts):
    """What the given texts give (reading.forms given): (values, literals). literals are the numbers in digits as written,
    commas out."""
    values, literals = [], set()
    for text in texts:
        for literal, vals, _, base in number_values(text):
            literals.add(literal.replace(",", ""))
            if base is not None:
                values.append(base)
            values.extend(vals)
        values.extend(spelt_values(BRACES.sub(" ", text)))
    return values, literals


def _same(a, b):
    return abs(a - b) <= 1e-9 * max(abs(a), abs(b))


def ungiven_numbers(words, given):
    """The numbers in digits of a cue's words that are not given (reading.forms match and constant), as written."""
    values, literals = given
    out = []
    for literal, vals, time, _ in number_values(words):
        if literal.replace(",", "") in literals or any(_same(v, g) for v in vals for g in values):
            continue
        if time and any(_same(v * t, size) for v in vals for t in time for unit in VALUES["time"].values() for size in unit if size > t):
            continue
        out.append(literal)
    return out


# Worked numbers (formats/cues.json reading.worked): structure, and statements whose working code checks.

WORKED = CUES["reading"]["worked"]
JOINS = set(WORKED["joins"])
BRACKETS = set(WORKED["brackets"])
OPERATORS = WORKED["operators"]
RELATIONS = WORKED["relations"]
COMPARISONS = ("<", ">", "≤", "≥")
NAME_CHAR = re.compile(r"[A-Za-z_]")
WORD_RUN = re.compile(r"[A-Za-z_][A-Za-z0-9_]*")
CHOICES = 64


def _is_time(word):
    return _listed(VALUES["time"], word) is not None


def _letters_at(text, i):
    m = LETTERS.match(text, i)
    return m.group(0) if m else None


def _named_by(letters, digits):
    """Whether letters right after an integer of so many digits make it structure (reading.worked structure)."""
    if _is_time(letters):
        return False
    return _listed(VALUES["scale"], letters) is None or (len(letters) == 1 and letters.islower() and digits == 1)


def _name_ends_at(text, end):
    """Whether a name (reading.worked structure) ends right before end: a run of letters and _ not right after a digit, or the
    letters after an integer that they make structure, as the k of 2k."""
    i = end
    while i > 0 and NAME_CHAR.match(text[i - 1]):
        i -= 1
    if i == end:
        return False
    if i > 0 and text[i - 1].isdigit():
        j = i
        while j > 0 and text[j - 1].isdigit():
            j -= 1
        return "_" not in text[i:end] and _named_by(text[i:end], i - j)
    return True


def _structure(text, start, end):
    """Whether the number text[start:end] is structure (reading.worked structure)."""
    literal = text[start:end]
    if "." in literal or "," in literal:
        return False
    a, b = start, end
    while a > 0 and not text[a - 1].isspace():
        a -= 1
    while b < len(text) and not text[b].isspace():
        b += 1
    if not any(ch in JOINS or ch in BRACKETS for ch in text[a:b]):
        return False
    after = _letters_at(text, end)
    if after:
        return _named_by(after, end - start)
    if start > 0 and text[start - 1] in JOINS and _name_ends_at(text, start - 1):
        return True
    if end < len(text) and text[end] in JOINS and end + 1 < len(text) and NAME_CHAR.match(text[end + 1]):
        word = WORD_RUN.match(text, end + 1).group(0)
        return not (text[end] == "/" and _is_time(word))
    return False


def _known(item, known):
    """Whether a number of the words is given (reading.forms match and constant) by known: (values, literals)."""
    values, literals = known
    literal, vals, time = item["literal"], item["forms"], item["time"]
    if literal.replace(",", "") in literals or any(_same(v, g) for v in vals for g in values):
        return True
    return bool(time) and any(_same(v * t, size) for v in vals for t in time for unit in VALUES["time"].values() for size in unit if size > t)


def _tokens(text):
    """The words as reading.worked tokens reads them: (kind, payload, start, end); kind num, op, rel, open, close, word, stop.
    Every number of the words is also returned, in order, each with whether it is structure."""
    numbers = []
    marks = {}
    for m in NUMBER.finditer(text):
        base = _digits_value(m.group(0))
        word = _word_after(text, m.end())
        factors = _listed(VALUES["scale"], word) if word else None
        forms = set() if base is None else {base * f for f in factors} if factors else {base}
        item = {"literal": m.group(0), "start": m.start(), "end": m.end(), "base": base, "forms": forms,
                "time": _listed(VALUES["time"], word) if word and base is not None else None,
                "structure": _structure(text, m.start(), m.end())}
        if not item["structure"]:
            percent = m.end() < len(text) and text[m.end()] == "%"
            stop = m.end() + 1 if percent else m.end()
            if factors and not percent:
                rest = text[stop:]
                skip = 1 if rest.startswith(" ") else 0
                stop += skip + len(word)
            item["values"] = [] if base is None else [base / 100] if percent else [base * f for f in factors] if factors else [base]
            item["percent"] = percent
            marks[m.start()] = (item, stop)
        numbers.append(item)
    signs = sorted((k for k in list(OPERATORS) + list(RELATIONS) if not WORD_RUN.fullmatch(k)), key=len, reverse=True)
    out, i = [], 0
    while i < len(text):
        ch = text[i]
        if i in marks:
            item, stop = marks[i]
            out.append(("num", item, i, stop))
            i = stop
            continue
        if ch.isspace() or unicodedata.category(ch) == "Sc":
            i += 1
            continue
        if ch in "()":
            out.append(("open" if ch == "(" else "close", ch, i, i + 1))
            i += 1
            continue
        m = WORD_RUN.match(text, i)
        if m:
            w = m.group(0).lower()
            if w in OPERATORS:
                out.append(("op", (OPERATORS[w], True), i, m.end()))
            elif w in RELATIONS:
                out.append(("rel", (RELATIONS[w], True), i, m.end()))
            else:
                out.append(("word", w, i, m.end()))
            i = m.end()
            continue
        sign = next((k for k in signs if text.startswith(k, i)), None)
        if sign:
            out.append(("op" if sign in OPERATORS else "rel", ((OPERATORS if sign in OPERATORS else RELATIONS)[sign], False), i, i + len(sign)))
            i += len(sign)
            continue
        if ch.isdigit():   # a digit the number token does not read, as in x43: part of a word
            j = i
            while j < len(text) and (text[j].isalnum() or text[j] == "_"):
                j += 1
            out.append(("word", text[i:j], i, j))
            i = j
            continue
        out.append(("stop", ch, i, i + 1))
        i += 1
    return out, numbers


class _NoStatement(Exception):
    pass


class _Reader:
    """One statement read from tokens at p (reading.worked statement)."""

    def __init__(self, tokens):
        self.t = tokens

    def kind(self, p, *kinds):
        return p < len(self.t) and self.t[p][0] in kinds

    def operand_at(self, p):
        """Whether an operand, an opening bracket, or a minus sign before one starts at p."""
        if self.kind(p, "num", "open"):
            return True
        return self.kind(p, "op") and self.t[p][1] == ("-", False) and self.operand_at(p + 1)

    def units(self, p):
        while p < len(self.t) and (self.t[p][0] == "word" or self.t[p][0] in ("op", "rel") and self.t[p][1][1] and not self.operand_at(p + 1)
                                   or self.t[p][0] == "op" and self.t[p][1] == ("/", False) and self.kind(p + 1, "word")):
            p += 1
        return p

    def binary(self, p, ops):
        """An operator of ops at p with an operand after it: True; a sign with none: no statement; else False."""
        if not self.kind(p, "op") or self.t[p][1][0] not in ops:
            return False
        if self.operand_at(p + 1):
            return True
        if not self.t[p][1][1]:
            raise _NoStatement
        return False

    def side(self, p):
        node, q, last = self.sum(p)
        return node, q, last

    def sum(self, p):
        node, p, last = self.product(p)
        while self.binary(p, ("+", "-")):
            op = self.t[p][1][0]
            right, p, last = self.product(p + 1)
            node = (op, node, right)
        return node, p, last

    def product(self, p):
        node, p, last = self.unary(p)
        while self.binary(p, ("*", "/")):
            op = self.t[p][1][0]
            right, p, last = self.unary(p + 1)
            node = (op, node, right)
        return node, p, last

    def unary(self, p):
        if self.kind(p, "op") and self.t[p][1] == ("-", False) and self.operand_at(p + 1):
            node, p, last = self.unary(p + 1)
            return ("neg", node), p, last
        return self.power(p)

    def power(self, p):
        node, p, last = self.primary(p)
        if self.binary(p, ("^",)):
            right, p, last = self.unary(p + 1)
            node = ("^", node, right)
        return node, p, last

    def primary(self, p):
        if self.kind(p, "num"):
            return ("num", p), self.units(p + 1), p
        if self.kind(p, "open"):
            node, q, _ = self.sum(p + 1)
            if not self.kind(q, "close"):
                raise _NoStatement
            return node, self.units(q + 1), q
        raise _NoStatement

    def statement(self, p):
        """(sides, relations, next) for a statement at p, or None."""
        if p > 0 and self.t[p - 1][0] == "op" and not self.t[p - 1][1][1]:
            return None
        try:
            first, q, last = self.side(p)
            sides, rels = [(first, p, last)], []
            while self.kind(q, "rel"):
                r = q
                while self.kind(r, "rel"):
                    r += 1
                if not self.operand_at(r):
                    break
                found = [self.t[k][1][0] for k in range(q, r)]
                rel = next((x for x in found if x in COMPARISONS), "≈" if "≈" in found else "=")
                node, q2, last = self.side(r)
                sides.append((node, r, last))
                rels.append(rel)
                q = q2
        except _NoStatement:
            return None
        return (sides, rels, q) if rels else None


def _operands(node):
    if node[0] == "num":
        return [node[1]]
    return [p for child in node[1:] for p in _operands(child)]


def _value(node, choice):
    kind = node[0]
    if kind == "num":
        return choice[node[1]]
    if kind == "neg":
        v = _value(node[1], choice)
        return None if v is None else -v
    a, b = _value(node[1], choice), _value(node[2], choice)
    if a is None or b is None:
        return None
    try:
        v = a + b if kind == "+" else a - b if kind == "-" else a * b if kind == "*" else a / b if kind == "/" else math.pow(a, b)
    except (ZeroDivisionError, OverflowError, ValueError):
        return None
    return v if math.isfinite(v) else None


def _unit(item):
    """Half a unit of a number's last significant digit written, times its scale (reading.worked check), for a value v of it."""
    plain = "".join(str(unicodedata.digit(ch)) if unicodedata.category(ch) == "Nd" else ch for ch in item["literal"]).replace(",", "")
    if "." in plain:
        unit = 10.0 ** -len(plain.split(".", 1)[1])
    else:
        stripped = plain.rstrip("0")
        unit = 10.0 ** (len(plain) - len(stripped)) if stripped else 1.0
    return unit


def worked_text(v):
    """A value as a statement's hint writes it (reading.worked refused)."""
    if abs(v) < 1e15 and abs(v - round(v)) <= 1e-9 * max(1.0, abs(v)):
        return str(int(round(v)))
    return "%.6g" % v


def _rounded(item):
    """Whether a number is written rounded (reading.worked derived): with a decimal point, or a word of scale after it."""
    return "." in item["literal"] or item["values"] != [item["base"]]


def _holds(rel, a, b, lone, derived=False):
    if a is None or b is None:
        return False
    if rel == "=" and derived and lone is not None and _rounded(lone[0]):
        rel = "≈"   # a number written rounded stands for its value rounded (reading.worked derived)
    if rel == "=":
        return _same(a, b)
    if rel == "≈":
        if lone is None:
            return _same(a, b)
        item, value = lone
        ratio = value / item["base"] if item["base"] else 1.0
        return abs(a - b) <= _unit(item) * abs(ratio) / 2 + 1e-9 * max(abs(a), abs(b))
    return a < b or _same(a, b) and rel == "≤" if rel in ("<", "≤") else a > b or _same(a, b) and rel == "≥"


DERIVED = 300


APPROX = re.compile(r"(?:≈|~|\babout|\baround|\broughly|\bnearly)\s*$", re.I)


def _derivable(item, words, pool, approx=False):
    """Whether a number not given follows by plain arithmetic (reading.worked derived): it is, to the digit it is written to, a
    number of words or a given one (at most DERIVED of those, distinct) rounded, or one of the words' with one of those added,
    taken, times or over, rounded either way; with ≈ or about before it, within a twentieth of one of those. Two given numbers
    alone reach too much to stand for a working, unless they make a number with a point exactly."""
    if not item["values"]:
        return False
    plain = "".join(str(unicodedata.digit(ch)) if unicodedata.category(ch) == "Nd" else ch for ch in item["literal"]).replace(",", "")
    step = 10.0 ** -len(plain.split(".", 1)[1]) if "." in plain else 1.0
    others = list(dict.fromkeys(list(words) + list(pool)))[:DERIVED]
    for v in item["values"]:
        unit = step * (abs(v / item["base"]) if item["base"] else 1.0)
        # x rounded down or up to v's digit: within a unit, and x itself when x is already on that digit.
        near = lambda x: x is not None and (abs(v - x) <= 1e-9 * max(abs(v), abs(x)) or abs(v - x) < unit - 1e-9 * max(abs(v), abs(x)))   # noqa: E731
        if any(near(a) for a in others) or approx and any(abs(v - a) <= abs(a) / 20 for a in others):
            return True
        for a in words:
            for b in others:
                for x in (a + b, a - b, b - a, a * b, a / b if b else None, b / a if a else None):
                    if near(x):
                        return True
        # A number with a point that two given ones make exactly: a decimal that exact is no accident.
        if "." in plain:
            for a in others:
                for b in others:
                    if any(x is not None and _same(v, x) for x in (a + b, a - b, a * b, a / b if b else None)):
                        return True
    return False


def worked_refusals(words, given, worked=True):
    """The numbers of a typed verb's words that are refused (formats/cues.json tag.checks typed-number, reading.worked), in written
    order, each as (literal, hint). given is given_values of the given texts. worked is whether the room takes worked: without, no
    statement is read and only structure is spared."""
    plain = BRACES.sub(" ", words).replace("²", "^2").replace("³", "^3")   # a power written raised (reading.worked derived)
    tokens, numbers = _tokens(plain)
    known = (list(given[0]), set(given[1]))
    bare_hint = ("in the words was not given in any form by the learner, the question or your sentence; " +
                 ("a value you worked out goes up only with its working in the same words, from given numbers or results before it, as in "
                  "A x B = C, and code checks it" if worked else "a value worked out from given ones is not shown so"))
    refused = {}   # start -> hint
    in_statement = set()
    if worked:
        reader, p = _Reader(tokens), 0
        while p < len(tokens):
            if not reader.operand_at(p):
                p += 1
                continue
            found = reader.statement(p)
            if found is None:
                p += 1
                continue
            sides, rels, nxt = found
            p = nxt
            ops = [_operands(node) for node, _, _ in sides]
            items = [tokens[k][1] for side in ops for k in side]
            for item in items:
                in_statement.add(item["start"])
            unknown = [k for side in ops for k in side if not _known(tokens[k][1], known)]
            if not unknown:
                continue
            text = lambda i: plain[tokens[sides[i][1]][2]:tokens[sides[i][2]][3]]   # noqa: E731
            lone = [len(side) == 1 and sides[i][0][0] == "num" for i, side in enumerate(ops)]
            loose = next((k for i, side in enumerate(ops) for k in side if k in unknown
                          and not (i > 0 and lone[i] and rels[i - 1] in ("=", "≈"))), None)
            every = sorted({k for side in ops for k in side})
            lists = [tokens[k][1]["values"] for k in every]
            if any(not v for v in lists):
                hint = f"{text(0)} gives no number"
                for k in unknown:
                    refused.setdefault(tokens[k][2], hint)
                continue
            if math.prod(len(v) for v in lists) > CHOICES:
                lists = [v[:1] for v in lists]
            def check(choice):
                vals = [_value(node, choice) for node, _, _ in sides]
                for i, rel in enumerate(rels):
                    lone_side = (tokens[ops[i + 1][0]][1], vals[i + 1]) if lone[i + 1] else None
                    if not _holds(rel, vals[i], vals[i + 1], lone_side, derived=True):
                        return i, vals
                return None, vals
            # A statement that holds goes up, whichever of its numbers were given: true arithmetic is never refused, and its
            # numbers are given from then on (reading.worked derived).
            if any(check(dict(zip(every, combo)))[0] is None for combo in itertools.product(*lists)):
                for k in unknown:
                    item = tokens[k][1]
                    known[0].extend(item["forms"])
                    known[1].add(item["literal"].replace(",", ""))
                continue
            if loose is not None:
                hint = (f"{tokens[loose][1]['literal']} is a number the working in the words works from, and each one it works from must be "
                        "given or the result of a statement earlier in the words")
                for k in unknown:
                    refused.setdefault(tokens[k][2], hint)
                continue
            i, vals = check({k: tokens[k][1]["values"][0] for k in every})
            if vals[i] is None or vals[i + 1] is None:
                hint = f"{text(i if vals[i] is None else i + 1)} gives no number"
            elif rels[i] in ("=", "≈"):
                hint = f"{text(i)} comes to {worked_text(vals[i])}, not {text(i + 1)}"
            else:
                hint = f"{text(i)} {rels[i]} {text(i + 1)} does not hold, as {text(i)} comes to {worked_text(vals[i])}"
            hint += ": a statement in the words must hold, so write what its working comes to, a rounded value marked with ≈"
            for k in unknown:
                refused.setdefault(tokens[k][2], hint)
    # A number neither given nor in a statement follows by plain arithmetic from the words' other numbers (reading.worked derived).
    mine = [v for item in numbers if not item["structure"] and item["start"] not in refused
            and (item["start"] in in_statement or _known(item, known)) for v in item.get("values") or []]
    for item in numbers:
        if item["structure"] or item["start"] in refused or item["start"] in in_statement:
            continue
        if _known(item, known):
            continue
        if worked and _derivable(item, mine, known[0], APPROX.search(plain[:item["start"]]) is not None):
            mine.extend(item["values"])
            continue
        refused[item["start"]] = f"{item['literal']} {bare_hint}"
    return [(next(n["literal"] for n in numbers if n["start"] == s), refused[s]) for s in sorted(refused)]


def sketch_words(shape):
    """The words of a sketch's text shape: what comes after its place and its size."""
    return re.sub(r"^text \S+ \S+ (?:\d\d )?", "", shape)


def ink(node, parent=None):
    """Every text a figure shows or says, with where it is. Ids, addresses, paths and positions are not ink."""
    if isinstance(node, dict):
        for key, value in node.items():
            if key in ("from", "to") and isinstance(value, str) or key in ("at", "id", "stage", "file", "said", "pick"):
                continue
            if key == "from" and isinstance(value, dict):   # a builder: its words, and the words on its lines
                for text in [value.get("label"), value.get("value"), value.get("edge")] + [link.get("label") for link in value.get("links", [])]:
                    if text:
                        yield "from", text
            elif isinstance(value, str):
                if key in INK:
                    yield key, value
            elif key in ("rows", "columns", "cells") and isinstance(value, list):
                for item in value:
                    for text in item if isinstance(item, list) else [item]:
                        if isinstance(text, str):
                            yield key, text
                    if isinstance(item, dict):
                        yield from ink(item, key)
            elif key == "shapes":
                for shape in value:
                    if shape.startswith("text "):
                        yield key, sketch_words(shape)
            else:
                yield from ink(value, key)
    elif isinstance(node, list):
        for item in node:
            yield from ink(item, parent)


def strings(node, where=""):
    if isinstance(node, dict):
        for key, value in node.items():
            yield from strings(value, f"{where}.{key}" if where else key)
    elif isinstance(node, list):
        for i, value in enumerate(node):
            yield from strings(value, f"{where}[{i}]")
    elif isinstance(node, str):
        yield where, node


def at_path(node, path):
    """The values at a limit's path, where [] means each item: 'row.strips[].cells'."""
    found = [node]
    for step in re.findall(r"[A-Za-z]+|\[\]", path):
        found = [x for n in found if isinstance(n, list) for x in n] if step == "[]" else [n[step] for n in found if isinstance(n, dict) and step in n]
    return found


def schema_at(path, root):
    """The schema a limit's path lands on, following $ref."""
    def follow(node):
        while "$ref" in node:
            node = SCHEMA["$defs"][node["$ref"].rsplit("/", 1)[1]] if root is not TRACE else TRACE["$defs"][node["$ref"].rsplit("/", 1)[1]]
        return node
    node = follow(root)
    for step in re.findall(r"[A-Za-z]+|\[\]", path):
        node = follow(node["items"] if step == "[]" else node["properties"][step])
    return node


# What a value is, by its type: formats/types.json.

def type_row(name):
    """The row of types.json for a type, and the type its T stands for."""
    rows = {**{k: v for k, v in TYPES["tests"].items() if isinstance(v, dict)}, **TYPES["types"]}
    if name in rows:
        return rows[name], None
    outer = re.fullmatch(r"([a-z][a-z0-9]*)<(.+)>", name)
    if outer and f"{outer.group(1)}<T>" in rows:
        return rows[f"{outer.group(1)}<T>"], outer.group(2)
    return TYPES["reading"]["unknown"], None


def shape_of(name, columns=None):
    """What a value of a type is: {k: number, text, truth, nothing, any, hidden, list, row or object}. The places of an object
    and the items of a list stay type names until they are read. columns are a table's, for its rows."""
    if name == "row":
        return {"k": "row", "columns": columns}
    row, inner = type_row(name)
    fill = (lambda t: t) if inner is None else (lambda t: re.sub(r"\bT\b", inner, t))
    what = row["is"]
    if isinstance(what, str):
        return {"k": what}
    if "list" in what:
        return {"k": "list", "of": fill(what["list"]), "columns": columns}
    return {"k": "object", "class": what["class"], "places": {place: fill(t) for place, t in what["places"].items()}, "columns": columns}


def shape_from(value):
    """The shape of a value at hand: one somebody gave."""
    if value is None:
        return {"k": "nothing"}
    if isinstance(value, bool):
        return {"k": "truth"}
    if isinstance(value, (int, float)):
        return {"k": "number"}
    if isinstance(value, str):
        return {"k": "text"}
    if isinstance(value, list):
        return {"k": "list", "items": [shape_from(v) for v in value]}
    return {"k": "map", "entries": {key: shape_from(v) for key, v in value.items()}}


def inner(shape, what):
    return shape_of(what, shape.get("columns")) if isinstance(what, str) else what


def named(shape):
    return {"object": f"a {shape.get('class')}", "row": "a row of a table", "list": "a list", "map": "a map", "nothing": "nothing", "hidden": "an object the question provides"}.get(shape["k"], f"a {shape['k']}")


def members(shape):
    """The shapes of the items a collection holds."""
    if shape["k"] == "list":
        return shape["items"] if "items" in shape else [inner(shape, shape["of"])]
    if shape["k"] == "map":
        return list(shape["entries"].values())
    if shape["k"] == "text":
        return [{"k": "text"}]
    return [shape]


def step_shape(shape, step):
    """The shape one step of a path leads to. LookupError says why there is none."""
    k = shape["k"]
    if k == "any":
        return ANY
    if step in ("$len", "$last"):
        if k in ("list", "map", "text", "row"):
            return {"k": "number"}
        raise LookupError(f"{named(shape)} has no count")
    if step[0] == "[":
        quoted = step[1] == '"'
        key = step[2:-2] if quoted else step[1:-1]
        if k == "list" and not quoted:
            if "items" not in shape:
                return inner(shape, shape["of"])
            at = int(key) if re.fullmatch(r"-?\d+", key) else None
            if at is not None and not -len(shape["items"]) <= at < len(shape["items"]):
                raise LookupError(f"a list of {len(shape['items'])} has no place {at}")
            return shape["items"][at] if at is not None else (shape["items"][0] if len({json.dumps(s, sort_keys=True) for s in shape["items"]}) == 1 else ANY)
        if k == "text" and not quoted:
            return {"k": "text"}
        if k == "row" and not quoted:
            return ANY
        if not quoted:
            raise LookupError(f"{named(shape)} has no positions")
        step = key
    if k == "object":
        if step in shape["places"]:
            return inner(shape, shape["places"][step])
        raise LookupError(f"{named(shape)} has no place named {step}; it has {', '.join(shape['places'])}")
    if k == "row":
        if shape["columns"] is None or step in shape["columns"]:
            return ANY
        raise LookupError(f"the table has no column named {step}; it has {', '.join(shape['columns'])}")
    if k == "map":
        if step in shape["entries"]:
            return shape["entries"][step]
        raise LookupError(f"the map has no key {step}; it has {', '.join(list(shape['entries'])[:8])}")
    raise LookupError(f"{named(shape)} has no place named {step}")


def path_shape(shape, steps):
    for step in steps:
        shape = step_shape(shape, step)
    return shape


def item_steps(path):
    """A place of an item, from a path with no braces or from a placeholder that starts with a dot."""
    return re.findall(STEP, path.lstrip("."))


def item_shape(shape, steps):
    """Where a path into an item leads. $at, $key, $call, $out, $kids and $by are the engine's own places."""
    if steps and steps[0] in ITEM_PLACES:
        shape, steps = {"$at": {"k": "number"}, "$call": {"k": "text"}}.get(steps[0], ANY), steps[1:]
    return path_shape(shape, steps)


def bound_shape(ref, data, context):
    """The shape of what a placeholder with a scope reads, from the question's types and the values given. ANY where only a run can tell."""
    steps = re.findall(STEP, ref)
    scope, rest = steps[0], steps[1:]
    context = context or {}
    if scope == "in" and rest:
        if rest[0] in context.get("tables", {}):
            shape = shape_of("table", context["tables"][rest[0]])
        elif rest[0] in context.get("params", {}):
            shape = shape_of(context["params"][rest[0]])
        else:
            return ANY
        rest = rest[1:]
    elif scope == "out":
        if context.get("returns"):   # a function's answer has the type its signature names; a class's has none
            shape = shape_of(context["returns"])
        elif context.get("tables"):   # a question whose test data is tables answers with a table
            expected = context.get("tests", {}).get(data.get("test"), {}).get("expected")
            shape = shape_of("answer", expected.get("columns") if isinstance(expected, dict) else None)
        else:
            return ANY
    elif scope == "given" and rest and rest[0] in data.get("given", {}):
        shape, rest = shape_from(data["given"][rest[0]]), rest[1:]
    elif scope == "given" and rest and rest[0] in {d["name"] for d in data.get("derive", [])}:
        shape, rest = {"k": "number"}, rest[1:]
    else:
        return ANY
    return path_shape(shape, [step if not re.fullmatch(r"\[(?:[A-Za-z_]\w*|\.(?:\$at)?)\]", step) else "[0]" for step in rest])


def reached(shape, spec):
    """Every shape an item of a builder may have: the items of each or root, and what its links lead to."""
    found, queue = [], members(shape) if "each" in spec or shape["k"] == "list" else [shape]
    seen = set()
    while queue:
        item = queue.pop(0)
        mark = json.dumps(item, sort_keys=True, default=str)
        if mark in seen:   # the type table is finite, so the walk ends by itself
            continue
        seen.add(mark)
        found.append(item)
        for link in spec.get("links", []):
            if link.get("arrow") or link.get("back"):
                continue
            try:
                target = item_shape(item, item_steps(link["at"]))
            except LookupError:
                continue
            queue += [m for m in (members(target) if target["k"] in ("list", "map") else [target]) if m["k"] in ("object", "map", "list", "any", "row")]
    return found


def builder_paths(spec):
    """Every place of an item a builder reads: (the field, the path as steps, how it is written)."""
    out = [(field, item_steps(path), path) for field in ("mark", "key") if field in spec for path in [spec[field]]]
    out += [("pick", item_steps(path), path) for path in spec.get("pick", [])]
    out += [("links", item_steps(link["at"]), link["at"]) for link in spec.get("links", [])]
    for field, text in [(f, spec[f]) for f in ("label", "value", "tone", "edge") if f in spec] + [("links", link["label"]) for link in spec.get("links", []) if "label" in link]:
        out += [(field, item_steps(ref), "{{" + ref + "}}") for ref in refs(text) if ref[0] == "." and PLACEHOLDER.match(ref)]
    return out


def builder_problems(spec, at, holder, data, context):
    """A from: the fields its holder takes, and every path of it followed into the type of its value (figure.json, builder)."""
    out = []
    bad = lambda code, message: out.append((code, at, message))
    if ("each" in spec) == ("root" in spec):
        bad("bad-body", "a from names its data with each or with root: one of them, not " + ("both" if "each" in spec else "neither"))
        return out
    for field in spec:
        if field in TAKES and holder not in TAKES[field]:
            bad("bad-body", f"{field} is for a from in {' or '.join(TAKES[field])}, not in a {holder}")
    for field, other in NEEDS.items():
        if field in spec and other not in spec:
            bad("bad-body", f"{field} goes with {other}")
    picked = len(spec.get("pick", []))
    if holder == "band" and picked not in (0, 2) or holder in ("series", "network") and picked > 2:
        bad("bad-body", "a span picks its start and its end, a point its place and its value, a line its two ends")
    if holder == "series" and "value" in spec and not re.fullmatch(r"\{\{[^{}]+\}\}", spec["value"]):
        bad("bad-body", "a point's value is one placeholder")
    ref = refs(spec.get("each") or spec["root"])[0]
    of_run = bool(re.match(r"(run|was)\.", ref)) and "run" in data
    if ("fill" in spec or re.match(r"run\.\$(steps|calls)\b", ref)) and not of_run:
        bad("bad-body", "fill, and the steps and calls of a run, go with a value of the run: {{run.name}} and a data.run")
    if not PLACEHOLDER.match(ref) or ref[0] == ".":
        return out
    try:
        shape = bound_shape(ref, data, context)
    except LookupError:
        return out   # the placeholder itself is refused where every placeholder is read
    if shape["k"] == "hidden":
        bad("no-right", f"{{{{{ref}}}}} is an object the question provides: its state is hidden, so nothing is made from it")
        return out
    items = reached(shape, spec)
    for field, steps, written in builder_paths(spec):
        reasons = []
        for item in items:
            try:
                item_shape(item, steps)
                break
            except LookupError as error:
                reasons.append(str(error))
        else:
            if reasons:
                bad("unbound-name", f"{field}: {written} reads nothing in an item of {{{{{ref}}}}}: {reasons[0]}")
    return out


def rights(room, has=None):
    """What a session may do: formats/cues.json's function of the room and of what the question has. has is {tests, estimates, figures,
    stages}; with none, the question is taken to have everything, which is how a cue's grammar alone is read."""
    allowed = set()
    for verb, rooms in CUES["rights"]["verbs"].items():
        if verb != "about" and room in rooms and (not rooms[room] or has is None or any(has.get(need) for need in rooms[room])):
            allowed.add(verb)
    values = "none" if has is None else "tests" if has["tests"] else "estimates" if has["estimates"] else "neither"
    return {"verbs": allowed, "views": room in CUES["rights"]["takes"]["views"], "values": values, "illustration": values == "neither" and room != "interview"}


def has_of(context):
    """What a question has, from its context. None when no question is at hand."""
    if context is None:
        return None
    return {name: bool(context.get(name)) for name in CUES["rights"]["has"]}


def derived(data):
    """What data.derive works out from the single numbers under data.given, by the estimate evaluator. ValueError says why a formula is none."""
    from system_design import evaluate, BUILTINS
    # A number as a JSON reader holds it: one double, so a whole number past 2^53 is the nearest double and a whole double
    # up to it is the whole number (round takes it as places).
    held = lambda v: (float(v) if isinstance(v, int) and abs(v) > 2 ** 53 else int(v) if isinstance(v, float) and v.is_integer() and abs(v) <= 2 ** 53 else v)
    names = {**BUILTINS, **{name: held(value) for name, value in data.get("given", {}).items() if is_number(value)}}
    out = {}
    for entry in data.get("derive", []):
        text = entry["formula"]
        if not re.fullmatch(r"[A-Za-z0-9_.+\-*/%(), ]*", text) or text.startswith(" ") or re.search(r",\s*\)", text):
            raise ValueError(f"bad-text|{entry['name']} is not a formula on one line: {text}")
        try:
            tree = ast.parse(text, mode="eval")
        except SyntaxError:
            raise ValueError(f"bad-text|{entry['name']} is not a formula: {text}") from None
        if any(isinstance(node, ast.Constant) for node in ast.walk(tree)):
            raise ValueError(f"typed-number|the formula for {entry['name']} holds a number of its own: a formula holds names only, so state that number as a value the figure shows, by name")
        try:
            value = held(evaluate(text, names))
        except ZeroDivisionError:
            raise ValueError(f"bad-text|the formula for {entry['name']} divides by nothing") from None
        except ValueError as error:
            raise ValueError(("unbound-name|" if "unknown name" in str(error) else "bad-text|") + f"the formula for {entry['name']}: {error}") from None
        except (ArithmeticError, TypeError) as error:   # an overflow, a function given the wrong count or kind of values
            raise ValueError(f"bad-text|the formula for {entry['name']}: {error}") from None
        if not is_number(value) or not math.isfinite(value):
            raise ValueError(f"bad-text|the formula for {entry['name']} gives no finite number")
        out[entry["name"]] = names[entry["name"]] = value
    return out


def format_agrees():
    """The schema, figure.json, types.json and cues.json say the same thing wherever two of them say it."""
    out, defs = [], SCHEMA["$defs"]
    placed = {}   # the places of the schema that a limit or a name's length sizes, each with the size it must hold
    for limit in RULES["limits"]["list"]:
        most = max(limit[room] for room in ROOMS)
        if limit.get("kind") not in ("budget", "drawing"):
            out.append(f"figure.json's limit {limit['id']} is not marked budget or drawing")
        if limit.get("for") not in ("maker", "engine"):
            out.append(f"figure.json's limit {limit['id']} does not say who can count it: the maker of a figure, or only the engine")
        path = limit.get("count") or limit.get("length")
        if path:
            root = {"scene": defs["scene"], "trace": TRACE}.get(limit.get("of"), defs["figure"])
            node = schema_at(path, root)
            placed[id(node)] = most
            if node.get("maxItems" if "count" in limit else "maxLength") != most:
                out.append(f"figure.json's limit {limit['id']} is {most} at most, but the schema says {node.get('maxItems' if 'count' in limit else 'maxLength')}")
    # Every other size in the schema is a general budget or the length of a name: no number is there for one figure's sake.
    names, most_of = RULES["limits"]["names"], lambda limit: max(LIMITS[limit][room] for room in ROOMS)
    for name in ("id", "slug", "word", "field", "bound", "path", "address", "formula", "date"):
        placed[id(defs[name])] = names[name]
    shapes = defs["picture"]["properties"]["sketch"]["properties"]["parts"]["items"]["properties"]["shapes"]
    given = defs["drawn"]["properties"]["given"]
    placed |= {id(defs["mark"]["properties"]["text"]): names["mark"], id(shapes["items"]): names["shape"], id(shapes): most_of("sketch-shapes"),
               id(defs["mark"]["properties"]["at"]): max(rule["targets"] for rule in RULES["marks"].values() if isinstance(rule, dict)),
               id(defs["card"]["properties"]["items"]): most_of("card-lines"), id(defs["derive"]): most_of("given-values"), id(given): most_of("given-values"),
               id(defs["say"]["properties"]["stages"]["additionalProperties"]): most_of("say"),
               id(defs["drawn"]["properties"]["marks"]): most_of("marks"), id(defs["scene"]["properties"]["marks"]): most_of("marks"), id(defs["scene"]["properties"]["alt"]): most_of("alt"),
               **{id(given["items"]["properties"][field]): most_of("given-values") for field in ("numbers", "texts", "dates")}}

    def sized(node, where):
        if isinstance(node, dict):
            for word, general in (("maxLength", GENERAL["text"]), ("maxItems", GENERAL["list"])):
                if isinstance(node.get(word), int) and node[word] != placed.get(id(node), general):
                    out.append(f"the schema's {word} of {node[word]} at {where} is no limit of figure.json: it should be {placed.get(id(node), general)}")
            for key, value in node.items():
                sized(value, f"{where}.{key}")
        elif isinstance(node, list):
            for value in node:
                sized(value, where)

    sized(defs, "$defs")
    closed = RULES["closed"]
    compare = defs["mark"]["properties"]["when"]["properties"]["is"]["enum"]
    for name, enum in (("form", FORMS), ("made", defs["made"]["enum"]), ("mark", defs["mark"]["properties"]["kind"]["enum"]),
                       ("steps", defs["data"]["properties"]["run"]["properties"]["steps"]["enum"]), ("rowStyle", defs["row"]["properties"]["style"]["enum"]),
                       ("gridStyle", defs["grid"]["properties"]["style"]["enum"]), ("treeStyle", defs["tree"]["properties"]["style"]["enum"]),
                       ("networkStyle", defs["network"]["properties"]["style"]["enum"]), ("series", defs["series"]["properties"]["kind"]["enum"]),
                       ("axis", defs["chart"]["properties"]["x"]["properties"]["kind"]["enum"]), ("scale", defs["chart"]["properties"]["y"]["properties"]["scale"]["enum"]),
                       ("fill", defs["from"]["properties"]["fill"]["enum"]), ("compare", compare), ("compare", defs["tones"]["items"]["properties"]["by"]["enum"]),
                       ("ends", defs["band"]["properties"]["ends"]["enum"]), ("opens", defs["data"]["properties"]["run"]["properties"]["opens"]["enum"]),
                       ("align", defs["grid"]["properties"]["align"]["items"]["enum"]), ("direction", defs["tree"]["properties"]["direction"]["enum"]),
                       ("direction", defs["network"]["properties"]["direction"]["enum"]), ("side", defs["treeNode"]["properties"]["side"]["enum"]),
                       ("lane", defs["node"]["properties"]["lane"]["enum"]),
                       ("shape", list(RULES["sketch"]["shapes"]))):
        if closed[name] != enum:
            out.append(f"figure.json's closed list {name} differs from the schema's")

    def enums(node, where):
        """Every list of words the schema closes is one figure.json lists, so none is closed without anybody saying so."""
        if isinstance(node, dict):
            if "enum" in node and node["enum"] not in list(closed.values()) + [["needs-run"]]:
                out.append(f"the schema closes a list of words at {where} that figure.json's closed does not hold")
            for key, value in node.items():
                enums(value, f"{where}.{key}")
        elif isinstance(node, list):
            for value in node:
                enums(value, where)

    enums(defs, "$defs")
    if set(closed["mark"]) != {name for name, rule in RULES["marks"].items() if isinstance(rule, dict)}:
        out.append("figure.json describes marks that the closed list doesn't hold")
    if set(closed["networkStyle"]) - set(RULES["layout"]):
        out.append("figure.json's layout misses a network style")
    fields = set(defs["from"]["properties"])
    if (set(TAKES) | set(NEEDS) | set(NEEDS.values())) - fields:
        out.append("figure.json's builder names a field the schema's from lacks")
    if {h for holders in TAKES.values() for h in holders} - set(HOLDERS) or set(HOLDERS.values()) - set(FORMS):
        out.append("figure.json's builder names a holder or a form that isn't one")
    if fields - {"each", "root"} - {f for f in RULES["builder"] if isinstance(RULES["builder"][f], str)} - {"tone", "tones", "fill"}:
        out.append("the schema's from has a field figure.json's builder does not explain")
    if not all(PLACEHOLDER.match("run." + name) for name in closed["recorder"]) or set(closed["scope"]) != set(SCOPED.pattern[1:SCOPED.pattern.index(")")].split("|")):
        out.append("figure.json's recorder names or scopes differ from what a placeholder may hold")
    builder = sub_schema("from")
    slot = lambda spec: json.loads(json.dumps(spec).replace("<value>", "{{in.name}}").replace("<name>", "name"))
    for word, spec in RULES["aliases"].items():
        if word != "about" and list(builder.iter_errors(slot(spec))):
            out.append(f"figure.json's alias {word} is not a builder the schema takes")
    styles = {"row": closed["rowStyle"], "grid": closed["gridStyle"], "tree": closed["treeStyle"], "network": closed["networkStyle"]}
    for word, view in CUES["views"].items():
        if word == "about":
            continue
        if view["form"] not in FORMS or "style" in view and view["style"] not in styles.get(view["form"], []) or view.get("series", "line") not in closed["series"]:
            out.append(f"cues.json's view {word} names a form, a style or a series the format doesn't have")
        if "acyclic" in view and view["acyclic"] not in styles.get(view["form"], []):
            out.append(f"cues.json's view {word} lays out a graph with no cycle in a style the format doesn't have")
        if "alias" in view and view["alias"] not in RULES["aliases"]:
            out.append(f"cues.json's view {word} names an alias figure.json doesn't have")
        if "type" in view and not ({view["type"], view["type"] + "<T>"} & set(TYPES["types"])):
            out.append(f"cues.json's view {word} reads its values as a type types.json doesn't have")
    held = CUES["rights"]
    if {verb for verb in held["verbs"] if verb != "about"} != set(CUES["verbs"]):
        out.append("cues.json's rights and its verbs are not the same verbs")
    for verb, rooms in held["verbs"].items():
        if verb != "about" and (set(rooms) - set(held["rooms"]) or {need for needs in rooms.values() for need in needs} - set(held["has"])):
            out.append(f"cues.json's rights for {verb} name a room or a thing a question can't have")
    # The type table: every row reads, sizes and draws with words the files have, and its drawing follows its own type.
    readings, sizes_known = set(TYPES["readings"]) - {"about"}, set(TYPES["sizes"]) - {"about"}
    for name, row in list(TYPES["types"].items()) + [(k, v) for k, v in TYPES["tests"].items() if isinstance(v, dict)] + [("unknown", TYPES["reading"]["unknown"])]:
        if row["stored"] not in readings or row["size"] not in sizes_known:
            out.append(f"types.json's {name} names a reading or a size it doesn't define")
        draw = row["draw"]
        if draw is None:
            continue
        if draw["form"] not in FORMS or "style" in draw and draw["style"] not in styles.get(draw["form"], []):
            out.append(f"types.json's {name} draws as a form or a style the format doesn't have")
        if "from" in draw:
            spec = slot(draw["from"])
            holder = {"row": "strip", "chart": "series"}.get(draw["form"], draw["form"])
            found = [e.message for e in builder.iter_errors(spec)]
            columns = ["name"] if row["stored"] == "table-rows" else None
            found += [m for _, _, m in builder_problems(spec, name, holder, {}, {"params": {"name": name.replace("<T>", "<int>")}, "tables": {"name": columns} if name == "table" else {}})]
            if found:
                out.append(f"types.json's {name} is not drawn by a builder that follows its own type: {found[0]}")
    if set(TYPES["text"]) - {"about"} != {"number", "digits", "endless", "text", "truth", "nothing", "date", "list", "map", "object", "space"}:
        out.append("types.json's text rules are not the ones the check shows values by")
    # The drawer's schema: the same fields as a figure's, and nothing a provider's structured output may refuse.
    drawn, figure = defs["drawn"]["properties"], defs["figure"]["properties"]
    plain = lambda s: {k: v for k, v in s.items() if k != "description"}
    for name, schema in drawn.items():
        if name == "given":  # the one block a stored figure keeps elsewhere: stamp moves it under data.given
            sizes_given = {schema["maxItems"]} | {schema["items"]["properties"][f]["maxItems"] for f in ("numbers", "texts", "dates")}
            if sizes_given != {LIMITS["given-values"]["lesson"]} or set(schema["items"]["properties"]) != {"name", *VALUE_FIELDS}:
                out.append("the drawer's given differs from the limit given-values or from the kinds of value it may hold")
        elif name == "derive":
            if plain(schema) != plain(defs["data"]["properties"]["derive"]):
                out.append("the drawer's derive differs from data.derive")
        elif name == "refuse":  # the drawer's answer that a figure is code's to make: never stored
            if set(schema["enum"]) - set(RULES["refusal"]["codes"]):
                out.append("the drawer's refuse names a code figure.json doesn't have")
        elif name not in figure or plain(schema) != plain(figure[name]):
            out.append(f"the drawer's schema differs from a figure's at {name}")
    if set(drawn) & {"format", "made", "data", "numbers", "illustration", "caption", "alt", "use"}:
        out.append("the drawer's schema lets a model write a field that code stamps")
    seen = set()

    def walk(schema, name):
        """Schema keywords only: a property may be named then or not, a keyword may not be one."""
        if set(schema) & {"oneOf", "anyOf", "allOf", "if", "then", "else", "not", "unevaluatedProperties"}:
            out.append(f"the drawer's schema reaches a choice between shapes in {name}")
        if "$ref" in schema:
            target = schema["$ref"].rsplit("/", 1)[1]
            if target not in seen:
                seen.add(target)
                walk(defs[target], target)
        for sub in list(schema.get("properties", {}).values()) + [schema[k] for k in ("items", "additionalProperties", "propertyNames") if isinstance(schema.get(k), dict)]:
            walk(sub, name)

    walk(defs["drawn"], "drawn")
    return out


def refs(text):
    return BRACES.findall(text)


def stamp(drawn, said=None, has=None):
    """What the engine does with a drawer's output before the full check: who made it, its example values and formulas and the
    learner's numbers under data, and the illustration stamp. said is {name: value}, which the engine chose. has is what the question has."""
    drawn = dict(drawn)
    given = {entry["name"]: next((entry[field] for field in VALUE_FIELDS if field in entry), None) for entry in drawn.pop("given", [])}
    derive = drawn.pop("derive", None)
    data = ({"given": given | dict(said or {})} if given or said else {}) | ({"derive": derive} if derive else {}) | ({"said": list(said)} if said else {})
    stamped = {"illustration": True} if has is not None and not has["tests"] and not has["estimates"] else {}
    return {"format": FORMAT, "made": "drawer", **stamped, **drawn, **({"data": data} if data else {})}


def body_problems(fig, where, room, data=None, context=None):
    """One figure's body: the lists, ids and names inside it. Returns the problems, the part ids, and the texts words can match."""
    out, form = [], fig["form"]
    bad = lambda code, at, message: out.append((code, f"{where}{at}", message))
    bodies = [f for f in FORMS if f in fig]
    if bodies != [form]:
        bad("bad-body", "form", f"a {form} needs a {form} body and no other; it has {bodies or 'none'}")
        return out, {}, [], True, []  # nothing inside it can be read, so its marks are not judged
    body, ids, texts, made_from, others = fig[form], {}, [], False, []
    groups = [g["id"] for g in fig.get("reveal", [])]
    used = set()

    def revealed(item, at):
        if "reveal" in item:
            used.add(item["reveal"])
            if item["reveal"] not in groups:
                bad("bad-id", at, f"no reveal group is named {item['reveal']}")

    def part(item, at, kind, text=None):
        if "id" in item:
            if item["id"] in ids or item["id"] in KEPT:
                bad("bad-id", at, f"two parts are named {item['id']}" if item["id"] in ids else f"{item['id']} is a word cues use, so no part can be named it")
            ids[item["id"]] = kind
        revealed(item, at)
        for t in [text] if text else [item.get(k) for k in ("label", "text", "name")]:
            if t:
                texts.append(t)

    def listed(holder, written, kind, at):
        """A list is written out or made by from, never both, and a from is a builder its holder takes."""
        nonlocal made_from
        has = [k for k in written if k in holder] + (["from"] if "from" in holder else [])
        if len(has) != 1:
            bad("bad-body", at, f"write {' or '.join(written)}, or bind it with from: one of them, not {'both' if has else 'neither'}")
        if "from" in holder:
            made_from = True
            out.extend(builder_problems(holder["from"], f"{where}{at}.from", kind, data or {}, context))

    if form == "row":
        if body.get("back") and (body.get("style") != "linked" or any("from" in strip for strip in body["strips"])):
            bad("bad-body", "row.back", "back is for a linked row of written cells; a from draws its links back from a link marked back")
        for i, strip in enumerate(body["strips"]):
            listed(strip, ["cells"], "strip", f"row.strips[{i}]")
            part(strip, f"row.strips[{i}]", "strip")
            for j, cell in enumerate(strip.get("cells", [])):
                part(cell, f"row.strips[{i}].cells[{j}]", "cell")
    elif form == "grid":
        listed(body, ["cells"], "grid", "grid")
        if len(groups) >= 2 and ("columns" in body or "from" in body or body.get("index")):
            # A grid's rows, which can name no group, are its second under column headings (a from may make them) or an
            # index, and else its first (figure.json reveal.order).
            used.add(groups[1])
        cells = body.get("cells", [])
        if len({len(r) for r in cells}) > 1:
            bad("bad-body", "grid.cells", "every row needs the same number of cells")
        for side, n in (("columns", len(cells[0]) if cells else 0), ("rows", len(cells))):
            spread = any(re.fullmatch(r"\{\{[^{}]+\}\}", heading) for heading in body.get(side, []))   # a bound heading gives one for each item
            if cells and side in body and not spread and len(body[side]) != n:
                bad("bad-body", f"grid.{side}", f"{len(body[side])} headings for {n} {side}")
        total = sum(len(r) for r in cells)
        if total > LIMITS["grid-cells"][room]:
            bad("too-many", "grid.cells", f"{total} cells; a grid holds at most {LIMITS['grid-cells'][room]} here")
        texts += [t for t in body.get("columns", []) + body.get("rows", []) + [c for r in cells for c in r] if t]
    elif form == "chart":
        if not ("series" in body or "bands" in body):
            bad("bad-body", "chart", "a chart needs series or bands")
        for i, series in enumerate(body.get("series", [])):
            listed(series, ["points"], "series", f"chart.series[{i}]")
            part(series, f"chart.series[{i}]", "series")
            for j, point in enumerate(series.get("points", [])):
                part(point, f"chart.series[{i}].points[{j}]", "point")
        for i, band in enumerate(body.get("bands", [])):
            listed(band, ["spans"], "band", f"chart.bands[{i}]")
            part(band, f"chart.bands[{i}]", "band")
            for j, span in enumerate(band.get("spans", [])):
                part(span, f"chart.bands[{i}].spans[{j}]", "span")
    elif form == "tree":
        listed(body, ["nodes"], "tree", "tree")
        nodes = body.get("nodes", [])
        for i, node in enumerate(nodes):
            part(node, f"tree.nodes[{i}]", "node")
        parent = {n["id"]: n.get("parent") for n in nodes}
        if nodes and sum(1 for p in parent.values() if p is None) != 1:
            bad("bad-id", "tree.nodes", "exactly one node has no parent: the root")
        children = {}
        for i, node in enumerate(nodes):
            if node.get("parent") is not None and node["parent"] not in parent:
                bad("bad-id", f"tree.nodes[{i}].parent", f"no node is named {node['parent']}")
            children[node.get("parent")] = children.get(node.get("parent"), 0) + 1
            depth, at = 0, node["id"]
            while parent.get(at) is not None and depth <= len(nodes):
                depth, at = depth + 1, parent[at]
            if depth > len(nodes):
                bad("bad-id", f"tree.nodes[{i}].parent", "a node is its own ancestor")
        most = max([n for p, n in children.items() if p is not None], default=0)
        if body.get("style") == "binary" and most > 2:
            bad("bad-body", "tree.nodes", f"a node of a binary tree has a left place and a right place, and one has {most} children")
    elif form == "network":
        listed(body, ["nodes"], "network", "network")
        style = body.get("style", "flow")
        for i, node in enumerate(body.get("nodes", [])):
            at = f"network.nodes[{i}]"
            part(node, at, "node", node.get("label", node["id"]))
            if "start" in node and style != "states":
                bad("bad-body", at, f"start belongs to the states style, and this is {style}")
            if "of" in node:
                others.append((at, node["of"]))
            own = set()
            for j, box in enumerate(node.get("compartments", [])):
                revealed(box, f"{at}.compartments[{j}]")
                if "id" in box and box["id"] in own:
                    bad("bad-id", at, f"two compartments or lines of one node are named {box['id']}")
                own.add(box.get("id"))
                widths = {len(line["cells"]) for line in box["lines"] if "cells" in line} | ({len(box["columns"])} if "columns" in box else set())
                if len(widths) > 1:
                    bad("bad-body", f"{at}.compartments[{j}]", "every line of cells needs one text for each heading, and as many as the other lines")
                for line in box["lines"]:
                    if ("text" in line) == ("cells" in line):
                        bad("bad-body", f"{at}.compartments[{j}]", "a line holds text or cells: one of them")
                    if "id" in line and line["id"] in own:
                        bad("bad-id", at, f"two compartments or lines of one node are named {line['id']}")
                    own.add(line.get("id"))
                    revealed(line, at)
        names = {n["id"] for n in body.get("nodes", [])}
        if style == "states" and "nodes" in body and sum(1 for n in body["nodes"] if n.get("start")) != 1:
            bad("bad-body", "network.nodes", "a states figure names exactly one start")
        for i, edge in enumerate(body.get("edges", [])):
            part(edge, f"network.edges[{i}]", "edge", edge.get("label"))
            for end in ("from", "to"):
                if "nodes" in body and edge[end] not in names:
                    bad("bad-id", f"network.edges[{i}].{end}", f"no node is named {edge[end]}")
        housed = set()
        for i, group in enumerate(body.get("groups", [])):
            part(group, f"network.groups[{i}]", "group")
            for name in group["nodes"]:
                if name not in names or name in housed:
                    bad("bad-id", f"network.groups[{i}].nodes", f"{name} is no node, or is already in a group")
                housed.add(name)
    elif form == "sequence":
        for i, actor in enumerate(body["actors"]):
            part(actor, f"sequence.actors[{i}]", "actor", actor.get("label", actor["id"]))
            if "of" in actor:
                others.append((f"sequence.actors[{i}]", actor["of"]))
        names, frames = {a["id"] for a in body.get("actors", [])}, set()
        for i, frame in enumerate(body.get("frames", [])):
            part(frame, f"sequence.frames[{i}]", "frame")
            frames.add(frame["id"])
        for i, message in enumerate(body["messages"]):
            part(message, f"sequence.messages[{i}]", "message")
            for end in ("from", "to"):
                if end in message and message[end] not in names:
                    bad("bad-id", f"sequence.messages[{i}].{end}", f"no actor is named {message[end]}")
            if "frame" in message and message["frame"] not in frames:
                bad("bad-id", f"sequence.messages[{i}].frame", f"no frame is named {message['frame']}")
    elif form == "picture":
        if len([k for k in ("items", "sketch", "file") if k in body]) != 1:
            bad("bad-body", "picture", "a picture is items, or a sketch, or a kept file: exactly one")
        for i, item in enumerate(body.get("items", [])):
            part(item, f"picture.items[{i}]", "item", item.get("label", item["name"]))
        shapes = 0
        for i, piece in enumerate(body.get("sketch", {}).get("parts", [])):
            part(piece, f"picture.sketch.parts[{i}]", "part")
            for j, shape in enumerate(piece["shapes"]):
                shapes += 1
                if not SHAPES[shape.split(" ", 1)[0]].fullmatch(shape):
                    bad("bad-body", f"picture.sketch.parts[{i}].shapes[{j}]", f"not a shape the sketch grammar reads ({RULES['sketch']['reads']}): {shape[:40]}")
                elif shape.startswith("text ") and len(sketch_words(shape)) > LIMITS["sketch-words"][room]:
                    bad("too-long", f"picture.sketch.parts[{i}].shapes[{j}]", f"the words of a sketch's text hold {len(sketch_words(shape))} characters; the limit is {LIMITS['sketch-words'][room]} here")
        if shapes > LIMITS["sketch-shapes"][room]:
            bad("too-many", "picture.sketch", f"{shapes} shapes; a sketch holds at most {LIMITS['sketch-shapes'][room]} here")
    elif form == "card":
        if not ({"lines", "items", "from"} & set(body)) or "from" in body and "items" in body:
            bad("bad-body", "card", "a card needs lines or items, and its items are written or bound with from, not both")
        if "from" in body:
            listed({"from": body["from"]}, [], "card", "card")
        for kind in ("lines", "items"):
            for i, line in enumerate(body.get(kind, [])):
                part(line, f"card.{kind}[{i}]", kind[:-1], line.get("text") or line.get("key"))
    for i, mark in enumerate(fig.get("marks", [])):
        if "reveal" in mark:
            used.add(mark["reveal"])
            if mark["reveal"] not in groups:
                bad("bad-id", f"marks[{i}].reveal", f"no reveal group is named {mark['reveal']}")
    # A group that takes parts away or changes values changes the figure, as one that adds a part does (figure.json reveal.drop).
    used |= {g["id"] for g in fig.get("reveal", []) if g.get("drop") or g.get("given")}
    for group in groups[1:]:
        if group not in used:
            bad("empty-group", "reveal", f"no part appears with {group}")
    if len(set(groups)) != len(groups):
        bad("bad-id", "reveal", "two reveal groups share an id")
    for limit in RULES["limits"]["list"]:
        path = limit.get("count") or limit.get("length")
        if path and "of" not in limit:
            for value in at_path(fig, path):
                if value is not None and len(value) > limit[room]:
                    bad("too-many" if "count" in limit else "too-long", path, f"{len(value)}; the limit for {limit['id']} is {limit[room]} here")
    return out, ids, texts, made_from, others


def mark_problems(mark, at, fig, ids, texts, made_from, has_run, members=None):
    """A mark's own rules, and whether its addresses name something. members: in a scene, the figures an address may name."""
    out, rule = [], RULES["marks"][mark["kind"]]
    bad = lambda code, message: out.append((code, at, message))
    if len(mark["at"]) > rule["targets"]:
        bad("bad-mark", f"a {mark['kind']} takes {rule['targets']} target{'s' if rule['targets'] > 1 else ''}")
    if rule.get("to", False) != ("to" in mark):
        bad("bad-mark", f"a {mark['kind']} {'runs from at to to' if rule.get('to') else 'has no to'}")
    if rule.get("needsText") and "text" not in mark:
        bad("bad-mark", f"a {mark['kind']} needs its words")
    if len(mark.get("text", "")) > rule.get("text", 0):
        bad("too-long" if "text" in rule else "bad-mark", f"a {mark['kind']} holds {'at most ' + str(rule['text']) + ' characters' if 'text' in rule else 'no words'}")
    if mark.get("keep") and not has_run:
        bad("bad-mark", "keep goes with a run: a mark stays on what earlier steps named")
    sorts = {a[0] if a[:2] in ("x=", "y=") else "part" for a in mark["at"] + [mark.get("to", mark["at"][0])]}
    if mark["kind"] == "bracket" and len(sorts) > 1:
        bad("bad-mark", "a bracket's two ends are of one sort: two parts, two places on x or two levels on y")
    for address in mark["at"] + ([mark["to"]] if "to" in mark else []):
        special = STORED.fullmatch(address)
        if special:
            if address[0] in "xy" and (fig is None or fig["form"] != "chart"):
                bad("bad-target", f"{address} is a place on a chart's axis, and this is no chart")
            if address[0] == "$" and not has_run:
                bad("bad-target", f"{address} needs a run to read")
            if ".." in PLACE.sub("0", address) and mark["kind"] != "highlight":
                bad("bad-mark", f"{address} is a stretch of an axis, which only a highlight tints")
            continue
        filled = PLACE.sub("0", address)
        if not ADDRESS.fullmatch(filled):
            bad("bad-target", f"not an address: {address}")
            continue
        name, _, target = filled.rpartition(":") if ":" in filled.split('"')[0] else ("", "", filled)
        if members is not None:
            if name not in members:
                bad("bad-target", f"in a scene an address names its figure: {address}")
                continue
            target_ids, target_texts, target_from, form = members[name]
        elif name and name != fig["id"]:
            bad("bad-target", f"{address} names another figure; only a scene's own marks may")
            continue
        else:
            target_ids, target_texts, target_from, form = ids, texts, made_from, fig["form"]
        if target == "all":
            continue
        if form == "grid" and re.fullmatch(r"[0-9.]+", target) and "{{" not in address:
            bad("bad-target", f"a grid has no bare position: write a cell as row/column, a row as {target}/* or a column as */{target}")
        elif target.startswith('"'):
            words = key_of(target[1:-1])
            exact = [t for t in target_texts if key_of(t) == words]
            inside = [t for t in target_texts if re.search(rf"(?<!\w){re.escape(words)}(?!\w)", key_of(t))]
            if len(exact) > 1 or not exact and len(inside) > 1 and sorted(map(len, inside))[0] == sorted(map(len, inside))[1]:
                bad("ambiguous", f"more than one part says {target}")
            elif not exact and not inside and not target_from:
                bad("bad-target", f"nothing says {target}; the figure has {', '.join(sorted(target_ids)[:6])}")
        elif re.match(r"[a-z]", target):
            inside = "." in target and ">" not in target   # a part inside another: the outer one is written, even when a from fills it
            for name in re.split(r"[.>~]", target)[:2 if ">" in target else 1]:
                if name not in target_ids and (inside or not target_from):
                    bad("bad-target", f"no part is named {name}; the figure has {', '.join(sorted(target_ids)[:6])}")
    return out


def plain_read(value, steps):
    """A path into a value at hand. KeyError if it leads nowhere."""
    try:
        for step in steps:
            value = value[json.loads(step[1:-1]) if step[0] == "[" else step]
        return value
    except (KeyError, IndexError, TypeError, ValueError):
        raise KeyError(steps) from None


def static_value(text, data, context):
    """What one placeholder reads when no run is needed to tell: a given value, a formula's result, a test's own value. KeyError otherwise."""
    ref = refs(text)[0] if refs(text) else ""
    steps = re.findall(STEP, ref)
    if ref.startswith("given.") and len(steps) > 1:
        try:
            values = {**data.get("given", {}), **derived(data)}
        except ValueError:
            raise KeyError(ref) from None
        return plain_read(values, steps[1:])
    test = (context or {}).get("tests", {}).get(data.get("test"))
    if test and ref.startswith("in."):
        return plain_read(test.get("args", {}), steps[1:])
    raise KeyError(ref)


def claim_problems(fig, where, data, context):
    """What a mark claims, where code can check it without a run (figure.json, marks.claims)."""
    out = []
    spans = [span for band in fig.get("chart", {}).get("bands", []) for span in band.get("spans", [])]
    for i, mark in enumerate(fig.get("marks", [])):
        for address in mark["at"]:
            stretch = STRETCH.fullmatch(address.rpartition(":")[2] if not address.startswith("x=") else address)
            if not stretch:
                continue
            try:
                low, high = (static_value(end, data, context) for end in stretch.groups())
                if not low < high:
                    out.append(("bad-mark", f"{where}marks[{i}]", f"{address} is no stretch: it runs from a lower place to a higher one"))
                    continue
                starts, ends = [s for s in spans if s["start"] == stretch.group(1)], [s for s in spans if s["end"] == stretch.group(2)]
                for first in starts:
                    for second in ends:
                        if first is not second and not (static_value(second["start"], data, context) <= low and high <= static_value(first["end"], data, context)):
                            out.append(("bad-mark", f"{where}marks[{i}]", f"{address} runs from one span's start to another's end, which says the two share it, and they don't"))
            except (KeyError, TypeError):
                continue   # a value only a run can tell, or two that don't compare
    return out


def name_problems(doc, data, context, where=""):
    """Text rules and placeholders: every name binds to something that exists, every path leads somewhere in the type of its value,
    and a drawer binds no test, run or result."""
    out = []
    bad = lambda code, at, message: out.append((code, f"{where}{at}", message))
    given = set(data.get("given", {})) | {entry["name"] for entry in data.get("derive", [])}
    for at, text in strings(doc):
        if re.match(r"data\.derive\b", at):
            continue   # a formula is read where formulas are run
        if NEVER_TEXT.search(text):
            bad("bad-text", at, "a control character or an address on the web")
        if "{{" in BRACES.sub("", text) or "}}" in BRACES.sub("", text):
            bad("bad-text", at, "braces that are not a placeholder")
        if not re.match(r"data\b", at) and not AN_ADDRESS.search(at) and JOINED.search(text):
            bad("bad-text", at, "two placeholders side by side, or with only digits, dots or commas between them, read as one number: put words between them")
        in_from = bool(re.search(r"\.from\.(label|value|tone|edge|links\[\d+\]\.label)$", at))
        for ref in refs(text):
            scoped = SCOPED.match(ref)
            scope = "." if ref[0] == "." else scoped.group(1) if scoped else ""
            if not PLACEHOLDER.match(ref):
                hyphen = re.fullmatch(r"[a-z][a-z0-9_]*(-[a-z][a-z0-9_]*)+", ref)
                bad("bad-text", at, f"{{{{{ref}}}}} is not a placeholder: an estimate joins words with _, never -, so {{{{{ref.replace('-', '_')}}}}}" if hyphen
                    else f"{{{{{ref}}}}} is not a placeholder: a name, with no sums")
            elif scope == "." or "[." in ref:
                if not in_from:
                    bad("unbound-name", at, f"{{{{{ref}}}}} reads an item, and only the words of a from have items")
            if not PLACEHOLDER.match(ref) or scope == ".":
                continue
            if doc.get("made") == "drawer" and scope in ("in", "out", "run", "was"):
                bad("no-right", at, f"{{{{{ref}}}}}: a drawer binds no test, run or result")
                continue
            if LOOKUP.search(ref) and "run" not in data:
                bad("unbound-name", at, f"{{{{{ref}}}}} looks a place up by a variable of a run, and there is no data.run")
            before = len(out)
            if scope in ("in", "out"):
                test = context and context.get("tests", {}).get(data.get("test"))
                if "test" not in data or context and test is None:
                    bad("unbound-name", at, f"{{{{{ref}}}}} needs a test of this question in data.test")
                elif test and scope == "in" and re.split(r"[.\[]", ref)[1] not in test["args"]:
                    bad("unbound-name", at, f"the test has no argument named in {{{{{ref}}}}}")
            elif scope in ("run", "was"):
                if "run" not in data or context and data["run"]["solution"] not in context.get("solutions", []):
                    bad("unbound-name", at, f"{{{{{ref}}}}} needs a run of one of this question's solutions in data.run")
                elif ref.split(".")[1][0] == "$" and re.match(r"\$[a-z]+", ref.split(".")[1]).group(0) not in RULES["closed"]["recorder"]:
                    bad("unbound-name", at, f"the recorder has no name like the one in {{{{{ref}}}}}")
            elif scope == "given":
                if re.split(r"[.\[]", ref)[1] not in given:
                    bad("unbound-name", at, f"nothing was given under the name in {{{{{ref}}}}}")
            elif context is not None and ref not in context.get("estimates", []):
                have = context.get("estimates", [])
                bad("unbound-name", at, f"no estimate is named {ref}; " + (f"the estimates are {', '.join(have[:12])}" if have else "this question has none to bind: say it in words, or pick a form that needs no value"))
            if len(out) == before and scope:
                try:
                    bound_shape(ref, data, context)
                except LookupError as error:
                    bad("unbound-name", at, f"{{{{{ref}}}}} leads nowhere: {error}")
    return out


def problems(doc, context=None, room="page"):
    """Why a stored figure or scene would be refused, or [] if it would not. context is the question it belongs to:
    {estimates: [ids], tests: {id: {args, expected}}, params: {name: type}, returns: type, tables: {name: [columns]}, solutions: [ids],
    stages: [ids], figures: [ids]}. Without one, names are only read, not looked up. room is page, lesson, debrief, help or interview."""
    if isinstance(doc, dict) and isinstance(doc.get("format"), int) and doc["format"] > FORMAT:
        return [("newer-format", "format", f"this reads format {FORMAT}")]  # before the schema: a newer figure may hold words this one lacks
    errors = sorted(jsonschema.Draft202012Validator(SCHEMA).iter_errors(doc), key=lambda e: list(map(str, e.absolute_path)))
    if errors:
        return [("bad-format", "/".join(map(str, e.absolute_path)), e.message[:160]) for e in errors[:5]]
    out = []
    data, made = doc.get("data", {}), doc["made"]
    session, room = room, "lesson" if room in ("debrief", "help") else room
    figures = doc["figures"] if "figures" in doc else [doc]
    scene = "figures" in doc
    members = {}
    for i, fig in enumerate(figures):
        where = f"figures[{i}]." if scene else ""
        found, ids, texts, made_from, others = body_problems(fig, where, room, data, context)
        out += found
        for at, other in others:
            if context is not None and other not in context.get("figures", []):
                out.append(("bad-id", where + at, f"this question has no figure named {other}"))
        if fig["id"] in members or scene and fig["id"] == doc["id"] or fig["id"] in KEPT or doc["id"] in KEPT:
            out.append(("bad-id", where + "id", f"two figures are named {fig['id']}, or one has a word cues use as its id"))
        for j, group in enumerate(fig.get("reveal", [])):
            if group["id"] in KEPT:
                out.append(("bad-id", f"{where}reveal[{j}]", f"{group['id']} is a word cues use, so no group can be named it"))
        members[fig["id"]] = (ids, texts, made_from, fig["form"])
        for j, mark in enumerate(fig.get("marks", [])):
            out += mark_problems(mark, f"{where}marks[{j}]", fig, ids, texts, made_from, "run" in data)
        out += claim_problems(fig, where, data, context)
        for j, group in enumerate(fig.get("reveal", [])):
            # A drop names parts as a cross mark does; a given changes a value data.given already holds (figure.json reveal).
            drop = group.get("drop", [])
            for k in range(0, len(drop), RULES["marks"]["cross"]["targets"]):
                found = mark_problems({"kind": "cross", "at": drop[k:k + RULES["marks"]["cross"]["targets"]]}, f"{where}reveal[{j}].drop", fig, ids, texts, made_from, "run" in data)
                out += [p for p in found if p[0] != "bad-mark"]
            if j == 0 and drop:
                out.append(("bad-body", f"{where}reveal[{j}].drop", "the first group has nothing shown before it to take away"))
            for name in group.get("given", {}):
                if name not in data.get("given", {}):
                    out.append(("unbound-name", f"{where}reveal[{j}].given.{name}", f"data.given holds no {name} for this group to change"))
            if "stage" in group and context is not None and group["stage"] not in context.get("stages", []):
                out.append(("bad-id", f"{where}reveal[{j}].stage", f"no stage is named {group['stage']}"))
        if "file" in fig.get("picture", {}) and made != "writer":
            out.append(("no-right", f"{where}picture.file", "only a figure kept from before this format has a file"))
    if scene:
        for limit in RULES["limits"]["list"]:
            if limit.get("of") == "scene" and len(doc.get(limit["count"], [])) > limit[room]:
                out.append(("too-many", limit["count"], f"{len(doc[limit['count']])}; the limit for {limit['id']} is {limit[room]} here"))
        for i, place in enumerate(doc.get("place", [])):
            if len(place) != 2 or any(name not in members for name in place.values()):
                out.append(("bad-id", f"place[{i}]", "a place names a figure of the scene and one other it sits beside or below"))
        if "rows" in doc:
            named = [name for row in doc["rows"] for name in row]
            if "place" in doc:
                out.append(("bad-body", "rows", "rows and place are not written together"))
            if sorted(named + ([doc["aside"]] if "aside" in doc else [])) != sorted(members):
                out.append(("bad-id", "rows", "rows and aside name every figure of the scene once"))
        elif "aside" in doc:
            out.append(("bad-body", "aside", "aside goes with rows"))
        for i, join in enumerate(doc.get("joins", [])):
            start = join["from"].split(":")[0].split(".")[0]
            if start not in members or join["to"] not in members or start == join["to"]:
                out.append(("bad-target", f"joins[{i}]", "a join runs between two figures of its scene"))
            elif "on" in join and (members[start][3], members[join["to"]][3]) != ("grid", "grid"):
                out.append(("bad-target", f"joins[{i}]", "a join on two columns runs between two grids"))
            elif "on" not in join and "run" not in data:
                out.append(("bad-target", f"joins[{i}]", "a join needs a run to find the same object, or on and two columns to match"))
        for i, mark in enumerate(doc.get("marks", [])):
            out += mark_problems(mark, f"marks[{i}]", None, {}, [], False, "run" in data, members)
    # Who made it, what that maker may write, and what the room may show (figure.json, numbers.channels; cues.json, rights).
    if "run" in data:
        run = data["run"]
        if (run["steps"] == "change") != ("watch" in run):
            out.append(("bad-body", "data.run", "watch goes with steps: change, and only with it"))
        if "loop" in run and run["steps"] != "loop":
            out.append(("bad-body", "data.run", "loop picks a loop for steps: loop, and goes only with it"))
        on = run.get("test") or data.get("test") or "given"
        if on == "given" and "given" not in data:
            out.append(("unbound-name", "data.run", "a run needs a test, or values under data.given to run on"))
        elif on != "given" and context is not None and on not in context.get("tests", {}):
            out.append(("unbound-name", "data.run.test", "this question has no such test"))
    for field in {"writer": ("said",), "code": ("said",), "drawer": ("run", "test")}[made]:
        if field in data:
            out.append(("no-right", f"data.{field}", f"a figure made by the {made} can't carry {field}"))
    if session == "interview" and made == "writer" and not opens_with_example(doc):
        out.append(("no-right", "reveal", f"an interview shows only a figure's example groups, and {doc['id']} has none"))
    elif session == "interview" and made not in ("code", "writer"):
        out.append(("no-right", "made", "an interview shows an input and nothing else, and code makes that figure"))
    if "illustration" in doc and made != "drawer":
        out.append(("no-right", "illustration", "only the engine stamps a figure an illustration, and only a drawer's"))
    for name in data.get("said", []):
        if name not in data.get("given", {}):
            out.append(("unbound-name", "data.said", f"{name} is listed as said, and nothing under data.given has that name"))
    names = [entry["name"] for entry in data.get("derive", [])]
    if len(set(names)) != len(names) or set(names) & set(data.get("given", {})):
        out.append(("bad-id", "data.derive", "a formula's name is its own: no other formula and no given value has it"))
    else:
        try:
            derived(data)
        except ValueError as error:
            code, _, message = str(error).partition("|")
            out.append((code, "data.derive", message))
    if made == "drawer":
        has = has_of(context)
        own = {name: value for name, value in data.get("given", {}).items() if name not in data.get("said", [])}
        if own or "derive" in data:
            channel = rights(session, has)["values"]
            if channel != "neither":
                why = {"none": "there is no question at hand to say what it has", "tests": "this question has tests, so its values come from code: see, put, run and try",
                       "estimates": "this question has estimates: bind them by name"}[channel]
                out.append(("no-right", "data.given" if own else "data.derive", f"a drawer states no values here: {why}"))
            else:
                out += example_problems(doc, own, data, room)
        if has is not None and ("illustration" in doc) != (not has["tests"] and not has["estimates"]):
            out.append(("no-right", "illustration", "a drawer's figure is an illustration when its question has no tests and no estimates, and only then: the engine stamps it"))
    if made != "writer" and "numbers" in doc:
        out.append(("no-right", "numbers", "only a converted figure written with a solution carries numbers typed"))
    out += name_problems(doc, data, context)
    shown = list(ink({k: v for k, v in doc.items() if k != "data"}))
    typed = [(key, n) for key, text in shown for n in typed_numbers(text)]
    if made == "drawer":
        stray = [ch for _, text in shown for ch in digits_in(text)]
        if stray:
            out.append(("typed-number", "", f"a drawer's text holds no digit, and this one holds {stray[0]}: bind a value by name, or say it in words"))
    elif made == "writer" and bool(typed) != ("numbers" in doc):
        out.append(("typed-number", "numbers", f"{typed[0][1]} is typed by hand: bind it, or let the converting script flag the figure" if typed else "numbers typed is set, and no number is typed"))
    elif made == "code" and typed:
        out.append(("typed-number", "", f"{typed[0][1]} comes from nowhere: bind it or leave it out"))
    return out


def opens_with_example(doc):
    """Whether a figure's first reveal group is an example (figure.json reveal.role), so an interview may show it: the
    reading cuts the figure to its example groups. A scene with a figure of no reveal opens with a group of no role."""
    members = doc["figures"] if "figures" in doc else [doc]
    if any(not m.get("reveal") for m in members):
        return False
    first = members[0]["reveal"][0]["id"]
    return next(g.get("role") for m in members for g in m["reveal"] if g["id"] == first) == "example"


def is_number(value):
    return isinstance(value, (int, float)) and not isinstance(value, bool)


def example_problems(doc, given, data, room):
    """A drawer's example values (figure.json, numbers.examples): few, each one shown, none shown many times, and none summed in an address."""
    out = []
    bad = lambda code, at, message: out.append((code, at, message))
    limit = LIMITS["given-values"][room]
    count = sum(len(v) if isinstance(v, list) else 1 for v in given.values())
    if count > limit:
        bad("too-many", "data.given", f"{count} example values; a drawer gives at most {limit}")
    # What the figure shows of them: every text but the data and the addresses. A formula that names a value does not show it.
    shown = {name: [] for name in given}
    for at, text in strings({k: v for k, v in doc.items() if k != "data"}):
        if AN_ADDRESS.search(at):
            for place in PLACE.findall(text):
                if "{{given." in place and re.search(r"\}\}[+-]", place):
                    bad("no-right", at, f"{place} adds to an example value, which makes a number nobody stated: give that place a formula in derive")
            continue
        for ref in [ref for ref in refs(text) if ref.startswith("given.")]:
            name, index, rest = GIVEN_REF.match(ref).groups() if GIVEN_REF.match(ref) else (None, None, "")
            if name not in given:
                continue  # name_problems says so, or it is a formula's result
            size = len(given[name]) if isinstance(given[name], list) else None
            if index is not None and (size is None or not -size <= int(index) < size):
                bad("unbound-name", at, f"{{{{{ref}}}}} is past the values of {name}, which holds {size or 'one value, with no places'}")
                continue
            shown[name].append(int(index) % size if index is not None else None if not rest else "count")
    times = sum(len(binds) for binds in shown.values())
    if times > limit:
        bad("too-many", "data.given", f"the figure shows example values {times} times; at most {limit}. What follows from them is a formula in derive, or code's to draw: answer needs-run")
    for name, value in given.items():
        size, binds = len(value) if isinstance(value, list) else 1, shown[name]
        if not binds:
            bad("unbound-name", f"data.given.{name}", f"no text shows {name}: give only the values the figure shows")
        elif isinstance(value, list) and None not in binds and set(range(size)) - set(binds):
            missing = sorted(set(range(size)) - set(binds))
            bad("unbound-name", f"data.given.{name}", f"no text shows {name}[{missing[0]}]: give only the values the figure shows")
    return out


def drawn_problems(output, context=None, room="lesson", said=None):
    """A drawer's output: its own flat schema first, then its values, then every rule of a stored figure. A drawer that answers
    needs-run hands the figure to code, and that answer comes back as the one problem. said is {name: value}: the learner's own
    numbers, which the engine names."""
    errors = list(sub_schema("drawn").iter_errors(output))
    if errors:
        return [("bad-format", "/".join(map(str, e.absolute_path)), e.message[:160]) for e in errors[:5]]
    if "refuse" in output:
        extra = sorted(set(output) - {"id", "form", "title", "refuse"})
        if extra:
            return [("bad-format", "refuse", f"an answer of {output['refuse']} holds only id, form and title beside it, not {', '.join(extra)}")]
        return [(output["refuse"], "refuse", "a part that follows from other parts is code's to work out: the app asks code for the figure, and the drawer is not asked again")]
    names = [entry["name"] for entry in output.get("given", [])] + list(said or {})
    for i, entry in enumerate(output.get("given", [])):
        if len([field for field in VALUE_FIELDS if field in entry]) > 1:
            return [("bad-format", f"given/{i}", "an example value holds one kind of value, or none for a missing one")]
        if names.count(entry["name"]) > 1:
            return [("bad-id", f"given/{i}", f"two example values are named {entry['name']}")]
    return problems(stamp(output, said, has_of(context)), context, room)


def split_cues(group):
    """The cues of a tag's group: a ; outside double quotes ends one (formats/cues.json tag.split). A scan, not a pattern, so every
    client cuts a tag the same way."""
    cues, start, quoted = [], 0, False
    for i, ch in enumerate(group):
        if ch == '"':
            quoted = not quoted
        elif ch == ";" and not quoted:
            cues.append(group[start:i])
            start = i + 1
    cues.append(group[start:])
    return [c.strip(" ") for c in cues]


def spaced(text):
    """A cue's words split at spaces outside double quotes."""
    out, start, quoted = [], 0, False
    for i, ch in enumerate(text):
        if ch == '"':
            quoted = not quoted
        elif ch == " " and not quoted:
            out.append(text[start:i])
            start = i + 1
    out.append(text[start:])
    return [w for w in out if w]


def filled(words):
    """Words or a quoted value with their quotes removed and every \\x and two hex digits filled in (formats/cues.json reading.escapes)."""
    inner = words[1:-1] if len(words) >= 2 and words[0] == words[-1] == '"' else words
    return ESCAPE.sub(lambda m: chr(int(m.group(1), 16)), inner)


def plain_words(text):
    """A text's words as the echo check compares them (formats/cues.json tag.checks echo): lowercased, cut at every
    character that is not a letter or a digit."""
    return re.findall(r"[^\W_]+", text.lower())


FOLDED = ("show", "add", "unmark", "clear")
PLACEHOLDER_WORD = re.compile(r"[A-Z]+")


def _fold(word):
    """An id written with _ or in mixed case, as reading.named folds a data name: lowered, with _ as -. A word in capitals alone
    is left, since it is a placeholder of the grammar."""
    return word.lower().replace("_", "-") if "_" in word or (re.search(r"[A-Z]", word) and re.search(r"[a-z]", word)) else word


MARKING = ("point", "pointer", "highlight", "bracket", "cross", "arrow", "callout")


def _words(target):
    """A part written in mixed case or with _, read as its words in quotes (reading.spelling); anything else as it is."""
    plain = re.fullmatch(r"[A-Za-z][A-Za-z0-9_]*", target) and ("_" in target or (re.search(r"[A-Z]", target) and re.search(r"[a-z]", target)))
    return f'"{target}"' if plain else target


def folded_ids(cue):
    """A cue with each figure it names folded (reading.spelling): the figure after show, add, unmark or clear, and the figure
    before an address's colon; and with each part of point or a mark written in mixed case or with _ read as its words."""
    words = spaced(cue)
    out = [words[0]]
    marking = words[0] in MARKING
    for i, w in enumerate(words[1:]):
        if w.startswith('"') or (marking and (w in ("to", "as", "named") or (i > 0 and words[i] in ("as", "named")))):
            out.append(w)
            continue
        head, colon, rest = w.partition(":")
        if (colon or (i == 0 and words[0] in FOLDED)) and re.fullmatch(r"[A-Za-z][A-Za-z0-9_-]*", head):
            out.append(_fold(head) + colon + (_words(rest) if marking else rest))
        elif marking and not colon:
            out.append(_words(w))
        else:
            out.append(w)
    return " ".join(out)


# Mends (formats/cues.json reading.mends): outside an interview, a cue that does not fit its verb is read one obvious way.
MARKING_ADDRESS = re.compile(r'(?<![^\s])([a-z][a-z0-9]*(?:-[a-z0-9]+)*):((?=[A-Za-z0-9_.-]*[A-Z])(?=[A-Za-z0-9_.-]*[a-z0-9])[A-Za-z0-9][A-Za-z0-9_.-]*)(?![^\s])')


def _fits(cue):
    """Whether a cue matches its verb whole, its quoted words within the words token, and a mark's words within its mark."""
    verb = cue.split(" ", 1)[0]
    if verb not in VERBS or not LOOSE[verb].fullmatch(cue) or not VERBS[verb].fullmatch(cue):
        return False
    longest = (RULES["marks"].get(verb) or {}).get("text")
    if verb in WORDS_OF and isinstance(longest, int):
        words = LOOSE_WORDS_OF[verb].fullmatch(cue).group("WORDS")
        if words and len(filled(words)) > longest:
            return False
    return True


def mended(cue):
    """A cue read one obvious way (reading.mends): \\" in quotes as \\x22; commas between a put's or a try's values left out; a
    figure's part written with a capital, as F:M-2, read as its words, F:"M-2"; a note's line longer than the words token split at
    its last space before the bound; a pointer whose words its mark can't hold drawn as a callout."""
    out = cue.replace('\\"', "\\x22")
    verb = out.split(" ", 1)[0]
    parts = out.split('"')
    for i in range(0, len(parts), 2):
        if verb in ("put", "try"):
            parts[i] = re.sub(r",\s*(?=-?[0-9])", " ", parts[i])
        if verb in MARKING:
            parts[i] = MARKING_ADDRESS.sub(r'\1:"\2"', parts[i])
    if verb in LINES_VERBS:
        most = BOUNDS["words"][1]
        lines = []
        for i in range(1, len(parts), 2):
            text = parts[i]
            cut = text.rfind(" ", 0, most + 1)
            if len(text) > most and cut > 0 and len(text) - cut - 1 <= most:
                lines.append(i)
                parts[i] = text[:cut] + '" "' + text[cut + 1:]
    out = '"'.join(parts)
    if verb == "pointer":
        words = LOOSE_WORDS_OF["pointer"].fullmatch(out)
        words = words.group("WORDS") if words else None
        if words and len(filled(words)) > RULES["marks"]["pointer"]["text"]:
            out = "callout" + out[len("pointer"):]
    return out


# A cue's lines (formats/cues.json reading.lines): the verbs whose pattern takes <lines>, the most lines that token allows, and a cue
# made only of texts in double quotes, of any length.
LINES_VERBS = tuple(verb for verb, spec in CUES["verbs"].items() if "<lines>" in spec["pattern"])
LINES_MOST = int(re.search(r"\{0,([0-9]+)\}", CUES["tokens"]["lines"]).group(1)) + 1
TEXTS_ONLY = re.compile(r'"[^"]*"(?: "[^"]*")*')
NAMED_END = re.compile(r'^(.*") (named \S+)$')


def lines_over(before, cue):
    """The hint for a cue of texts alone that would carry the lines of the cue before it past the most (reading.lines), or None."""
    verb = before.split(" ", 1)[0] if before else None
    if verb in LINES_VERBS and TEXTS_ONLY.fullmatch(cue):
        return (f"a {verb} holds at most {LINES_MOST} lines, and a text after ; continues the {verb} before it only up to that: "
                f"put the rest in a second {verb}")
    return None


def carried(cues):
    """The cues of a tag with put carried over (formats/cues.json reading.carry): a cue whose second word is = right after a put,
    as written or itself carried, is read as put and that cue. Then a cue of texts alone right after a cue that takes lines
    continues its lines while they stay within the most (reading.lines)."""
    out = []
    for cue in cues:
        if out and out[-1].split(" ", 1)[0] == "put" and spaced(cue)[1:2] == ["="]:
            cue = "put " + cue
        elif (out and out[-1].split(" ", 1)[0] in LINES_VERBS and TEXTS_ONLY.fullmatch(cue)
              and out[-1].count('"') // 2 + cue.count('"') // 2 <= LINES_MOST):
            named = NAMED_END.match(out[-1])
            out[-1] = named.group(1) + " " + cue + " " + named.group(2) if named else out[-1] + " " + cue
            continue
        out.append(cue)
    return out


PART_BY_PART = ["part", "by", "part"]


def put_tail(words):
    """A put's words after the verb with its ending read off (formats/cues.json verbs.put): (words, parts, named). named and an id
    come last, part by part before them; a put whose values end in those words is read with the ending."""
    named = None
    if len(words) >= 2 and words[-2] == "named":
        named, words = words[-1], words[:-2]
    parts = words[-3:] == PART_BY_PART and len(words) > 5   # a name, its =, a value and the ending
    return (words[:-3] if parts else words), parts, named


def put_sets(cue):
    """A put's sets as the reader cuts them: [(name, rows, values as written)], a / starting the next row; and the view."""
    words, sets, view, name, rows, i = put_tail(spaced(cue)[1:])[0], [], None, None, [[]], 0
    while i < len(words):
        word = words[i]
        if name is None:
            name, i = word, i + 2
            continue
        if word == "as" and i + 1 < len(words):
            view = words[i + 1]
            break
        if word == "/":
            rows.append([])
        else:
            ends = word.endswith(",") and not (len(word) >= 2 and word[0] == word[-1] == '"')
            rows[-1].append(word[:-1] if ends else word)
            if ends:
                sets.append((name, rows))
                name, rows = None, [[]]
        i += 1
    if name is not None:
        sets.append((name, rows))
    return sets, view


def put_body_hint(cue, inputs):
    """Why the page would refuse a put's body, as far as how its names are drawn tells (formats/cues.json tag.checks bad-body),
    or None. The hint writes the cue's inputs each alone, the verb carried over."""
    sets, _ = put_sets(cue)
    alone = "put " + "; ".join(f"{name} = " + " / ".join(" ".join(r) for r in rows) for name, rows in sets)
    for name, rows in sets:
        if inputs.get(name) == "card" and (len(rows) > 1 or sum(len(r) for r in rows) > 1):
            return f"{name} holds one value, as a card; write it alone, as put {name} = {rows[0][0] if rows[0] else 'VALUE'}"
    if len(sets) > 1:
        for name, _ in sets:
            if name in inputs and inputs[name] not in ("row", "card"):   # a card's one value is a one-item row
                return (f"several names in one put are one figure, their lists in line, and {name} is no list; "
                        f"put each input alone: {alone}")
    return None


def try_values(cue):
    """The values of a try with values, its names and quoted texts taken out (formats/cues.json reading.values): what is read for
    numbers against the learner's last turn."""
    bare = re.sub(r'"[^"]*"', '""', cue[len("try "):])
    return re.sub(r"(?:^|, )[A-Za-z_][A-Za-z0-9_]* = ", " ", bare)


def cue_verdicts(tag, room="lesson", has=None, can=None, held=None, said=None, counts=None, sentence=None, inputs=None, turn=None):
    """How the reader takes one tag (formats/cues.json tag.checks): (kept, problems). kept is the cues it keeps, in
    written order; problems are (code, cue, hint), with an empty cue when the whole tag is dropped. has is what the question has;
    with none, only the grammar and the room are read. can is the client's verbs (formats/client.json); with none, every verb of
    the grammar. held is the verbs the session's policy holds now. said is the texts whose values the cue's words may hold (what the learner said, what the question states; the sentence is added), read by reading.forms; with none, the
    words are not read for numbers. counts is {cues, points} for the reply so far; it is updated in place with what is kept, so
    the counts run across every tag of one reply. sentence is the sentence the tag sits in; with none, a note is not checked
    for echo. inputs is how each input of the question is drawn (formats/board.schema.json now.inputs); with none, a put's
    body is not checked. turn is the learner's last turn, which a try's numbers must be in (reading.values); with said given and no
    turn, a try with values is dropped, and with no said, nothing is read for numbers."""
    whole = WRAPPER.fullmatch(tag)
    group = whole.group(1) if whole else ""
    cues = split_cues(group)
    if not whole or len(tag) > CUES["tag"]["longest"] or group.count('"') % 2 or "" in cues:
        return [], [("bad-format", "", "a tag is [BOARD cue; cue] with no other square bracket inside, its quotes paired, no empty cue, and short")]
    counts = counts if counts is not None else {"cues": 0, "points": 0}
    size = "interview" if room == "interview" else "lesson"
    may, kept, out = rights(room, has), [], []
    given = None
    read = carried(cues)
    for i, cue in enumerate(read):
        verb = cue.split(" ", 1)[0]
        problem = None
        if verb in VERBS and not LOOSE[verb].fullmatch(cue) and LOOSE[verb].fullmatch(folded_ids(cue)):
            cue = folded_ids(cue)
        if room != "interview" and verb in VERBS and not _fits(cue) and _fits(mended(cue)):
            cue = mended(cue)
            verb = cue.split(" ", 1)[0]
        if i and lines_over(read[i - 1], cue):
            problem = ("bad-format", lines_over(read[i - 1], cue))
        elif verb not in VERBS or not LOOSE[verb].fullmatch(cue):
            problem = ("bad-format", bad_format_hint(verb, cue))
        elif verb == "note" and not filled("".join(QUOTED.findall(cue))).replace("\n", ""):
            problem = ("bad-format", "a note's words are empty once their escapes are filled: write the words")
        elif can is not None and verb not in can:
            problem = ("newer-format", f"{verb} is not a verb this board performs yet")
        elif verb not in may["verbs"]:
            problem = ("no-right", f"{verb} is not for a {room}" + ("" if has is None else " on a question that has " + (", ".join(k for k, v in has.items() if v) or "nothing to run or bind"))
                       + ("; an interview shows no drawn figure, and of a stored one only its example groups: put up an input or a "
                          "one-line note with a verb the session sheet lists" if room == "interview" and verb in ("show", "add", "draw", "picture") else ""))
        elif held and verb in held:
            problem = ("no-right", f"{verb} is held by the session's policy now")
        elif not may["views"] and verb in NO_VIEW and not LOOSE_NO_VIEW[verb].fullmatch(cue):
            problem = ("no-right", f"an {room} shows an input only in the form the statement uses")
        elif room == "interview" and verb == "see" and spaced(cue)[1:2] == ["out"]:
            problem = ("no-right", "an interview shows an input and nothing else, never the expected answer")
        elif inputs is not None and verb == "put" and put_body_hint(cue, inputs):
            problem = ("bad-body", put_body_hint(cue, inputs))
        elif said is not None and verb == "try" and " = " in cue and (turn is None or ungiven_numbers(try_values(cue), given_values([turn]))):
            problem = ("typed-number", "a try's values are the learner's, and no last turn of theirs was given" if turn is None else
                       f"{ungiven_numbers(try_values(cue), given_values([turn]))[0]} is not in the learner's last turn: try runs on values they "
                       "just said; an input of your own goes up with put")
        elif said is not None and verb in WORDS_OF:
            words = LOOSE_WORDS_OF[verb].fullmatch(cue).group("WORDS")
            if given is None:
                given = given_values(list(said) + ([sentence] if sentence is not None else []))
            typed = worked_refusals(filled(words), given, room in CUES["rights"]["takes"]["worked"]) if words else []
            if typed:
                problem = ("typed-number", typed[0][1])
        if problem is None and not VERBS[verb].fullmatch(cue):
            most = BOUNDS["request" if verb == "draw" else "words"][1]
            over = next(q for q in QUOTED.findall(cue) if len(q) > most)
            problem = ("too-long", f"words in double quotes are at most {most} characters as written, and these have {len(over)}")
        if problem is None and verb in WORDS_OF:
            words = LOOSE_WORDS_OF[verb].fullmatch(cue).group("WORDS")
            longest = (RULES["marks"].get(verb) or {}).get("text")
            if words and isinstance(longest, int) and len(filled(words)) > longest:
                problem = ("too-long", f"a {verb}'s words hold at most {longest} characters, and these have {len(filled(words))}")
        # A line of a lesson's notes column (a note with no named where the room takes column) may restate its sentence.
        column = room in CUES["rights"]["takes"].get("column", []) and "named" not in cue.rsplit('"', 1)[-1].split()
        if problem is None and verb == "note" and sentence is not None and room != "interview" and not column:
            said_words = set(plain_words(sentence))
            mine = plain_words(filled(LOOSE_WORDS_OF[verb].fullmatch(cue).group("WORDS") or ""))
            if mine and all(w in said_words for w in mine):
                problem = ("echo", "every word of this note is in the sentence it goes with; a note says what the sentence doesn't (a name, a number, the rule in a few words), or leave it out")
        if problem is None:
            points = len(spaced(cue)) - 1 if verb == "point" else 0
            plain_step = verb == "step" and spaced(cue) == ["step"]   # a step with no number, back or end
            if verb == "point" and counts["points"] + points > CUES["tag"]["points"][size]:
                problem = ("too-many", f"more than {CUES['tag']['points'][size]} points in one reply")
            elif verb != "point" and counts["cues"] + 1 > CUES["tag"]["most"][size]:
                problem = ("too-many", f"more than {CUES['tag']['most'][size]} cues in one reply")
            elif plain_step and counts.get("steps", 0) >= 1:
                problem = ("too-many", "one step a reply: the board's report tells you what the next step does only after this one")
            elif verb == "point":
                counts["points"] += points
            else:
                counts["cues"] += 1
                if plain_step:
                    counts["steps"] = counts.get("steps", 0) + 1
        if problem:
            out.append((problem[0], cue, problem[1]))
        else:
            kept.append(cue)
    return kept, out


def form_of(verb):
    """A good cue of a verb, the first formats/cues.json good writes: the form a bad-format hint shows."""
    for good in CUES["good"]:
        for cue in split_cues(WRAPPER.fullmatch(good).group(1)):
            if cue.split(" ", 1)[0] == verb:
                return cue
    return None


SHEET_FORMS = json.loads((F / "sheet.json").read_text())["session"]
HINT_WORD = 40   # tag.checks bad-format: the code points of a word a hint names


def _grouped(pattern):
    """A verb's pattern, as the bad-format check reads it, with each token of session.forms.tokens it names caught as a group g1,
    g2, ... in written order: (pattern, the token of each group)."""
    names = []
    def one(m):
        names.append(m.group(1))
        return f"(?P<g{len(names)}><{m.group(1)}>)"
    marked = re.sub(r"<([a-z]+)>", lambda m: one(m) if m.group(1) in SHEET_FORMS["forms"]["tokens"] else m.group(0), pattern)
    return re.compile(expand(marked, LOOSE_TOKENS)), names


GOOD_WORDS = {}
for _good in CUES["good"]:
    for _cue in carried(split_cues(WRAPPER.fullmatch(_good).group(1))):
        GOOD_WORDS.setdefault(_cue.split(" ", 1)[0], []).append(spaced(_cue))
HINT_GROUPS = {verb: _grouped(spec["pattern"]) for verb, spec in CUES["verbs"].items()}


def _completions(verb, run):
    """What comes next after a run of a cue's words in each good cue that completes it (tag.checks bad-format), in good's order:
    None where the good cue ends there, else what that word stands for."""
    out = []
    for good in GOOD_WORDS.get(verb, []):
        for j in range(1, len(good) + 1):
            whole = " ".join(run + good[j:])
            if not LOOSE[verb].fullmatch(whole):
                continue
            out.append(_fit_name(verb, whole, len(" ".join(run)) + 1, good[j]) if j < len(good) else None)
    return out


def _fit_name(verb, whole, at, word):
    """What the word at `at` of a whole cue stands for: the meta-name and meaning of the token whose group starts there, else the
    word itself."""
    pattern, names = HINT_GROUPS[verb]
    m = pattern.fullmatch(whole)
    for i, token in enumerate(names, 1):
        if m and m.start(f"g{i}") <= at < m.end(f"g{i}"):
            meta = SHEET_FORMS["forms"]["tokens"][token]
            return f"{meta} ({SHEET_FORMS['means'][meta]})" if meta in SHEET_FORMS["means"] else meta
    return word


def bad_format_place(verb, cue):
    """Where a cue stops fitting its verb's form (tag.checks bad-format): (index of the word, or None for the end, fits). fits is
    what may come there, at most three; empty when the cue is whole before the word."""
    words = spaced(cue)
    place = next((i for i in range(1, len(words)) if not _completions(verb, words[:i + 1])), None)
    before = words[:place] if place is not None else words
    fits = []
    for name in _completions(verb, before):
        if name is not None and name not in fits:
            fits.append(name)
    return place, fits[:3]


def bad_format_hint(verb, cue):
    """Why a cue is no cue, in words a model can act on (formats/cues.json tag.checks bad-format): its first word is no verb, or
    the place where the words stop fitting the verb's form and what fits there, with a good cue of that verb to compare and a
    placeholder of the grammar named."""
    if verb not in VERBS:
        return f"{verb[:24] or 'nothing'} is no verb: a cue starts with one of the verbs the session sheet lists"
    words = spaced(cue)
    place, fits = bad_format_place(verb, cue)
    fit = " or ".join(fits)
    if place is None:
        out = f"{verb} stops before its form is whole" + (f": next it takes {fit}" if fit else "")
    else:
        word = words[place][:HINT_WORD]
        if not fits:
            out = f"{verb} is whole before {word}, and nothing more fits"
        else:
            out = f"{verb} stops fitting its form at {word}: there it takes {fit}"
            raw = words[place]
            # An address is never quoted whole; the words after its colon are.
            if ":" in raw and not raw.startswith('"'):
                figure, rest = raw.split(":", 1)
                if not rest.startswith('"') and not rest.startswith("#"):
                    out += f"; {word} is no address as written: name a part's id, or quote the words it shows after the colon, {figure}:\"{rest}\""
            elif not raw.startswith('"') and _completions(verb, words[:place] + [f'"{raw}"']):
                out += f"; {word} is no {fits[0]} as written: write it in double quotes, \"{word}\""
    stand = next((w.split(":")[0] for w in words[1:] if PLACEHOLDER_WORD.fullmatch(w.split(":")[0])), None)
    form = form_of(verb)
    return (out + (f"; a {verb} is written like {form}" if form else "")
            + (f"; {stand} is a placeholder of the grammar: write a name the session sheet lists" if stand else ""))


def cue_problems(tag, room="lesson", has=None, can=None, held=None, said=None, counts=None, sentence=None, inputs=None):
    """Why the reader drops a tag or cues of it, or [] if it keeps every cue: cue_verdicts' problems."""
    return cue_verdicts(tag, room, has, can, held, said, counts, sentence, inputs)[1]


# What a figure bound to a run shows at a step: figure.json, steps.

def place_parts(place):
    """'best' -> (None, 'best'); 'o3.next' -> ('o3', 'next'); 'o2[5]' -> ('o2', 5); 'o5[[0,1]]' -> ('o5', [0, 1])."""
    m = re.fullmatch(r"(o[0-9]+)(?:\.(\w+)|\[(.+)\])", place)
    if not m:
        return None, place
    return m.group(1), m.group(2) if m.group(2) is not None else json.loads(m.group(3))


def owner(stack, name):
    """The call whose variable a write to a bare name sets: the frame's own call, or for a name that call shares, the nearest call
    under it that owns the name, or the bottom of the stack (trace.schema.json, enter.shares)."""
    if name not in stack[-1]["shares"]:
        return stack[-1]
    for scope in reversed(stack[:-1]):
        if name in scope["names"] and name not in scope["shares"]:
            return scope
    return stack[0]


def apply_frame(state, frame):
    """One frame, in the order the trace schema gives: enter, new, set, del, exit. ValueError if a place is no place."""
    stack, heap = state["stack"], state["heap"]
    del stack[len(stack) - state["leaving"]:]   # a finished call's variables go when the next frame starts
    state["leaving"] = 0
    if "enter" in frame:
        enter, args = frame["enter"], dict(map(tuple, frame["enter"].get("args", [])))
        # by: the caller's variables as they stand when it makes the call ({{.$by}} of a call in {{run.$calls}}).
        state["calls"].append({"fn": enter["fn"], "text": enter["text"], "args": args, "parent": stack[-1]["call"] if stack else None,
                               "by": dict(stack[-1]["names"]) if stack else {}})
        stack.append({"fn": enter["fn"], "names": dict(args), "call": len(state["calls"]) - 1, "shares": set(enter.get("shares", []))})
    if not stack:
        raise ValueError("a frame runs inside a call, and no call has started")
    for name, made in frame.get("new", {}).items():
        heap[name] = copy.deepcopy(made)
    for place, value in frame.get("set", {}).items():
        obj, key = place_parts(place)
        if obj is None:
            owner(stack, key)["names"][key] = value
        elif obj not in heap:
            raise ValueError(f"{place} is a place in an object the trace never made")
        elif heap[obj]["kind"] == "object":
            heap[obj]["fields"][key] = value
        elif heap[obj]["kind"] == "map":
            entries = heap[obj]["entries"]
            if any(k == key for k, _ in entries):
                entries[:] = [[k, value if k == key else v] for k, v in entries]
            else:
                entries.append([key, value])
        elif heap[obj]["kind"] == "set":
            if key not in heap[obj]["items"]:
                heap[obj]["items"].append(key)
        else:
            items = heap[obj]["items"]
            if isinstance(key, bool) or not isinstance(key, int) or not 0 <= key <= len(items):
                raise ValueError(f"{place} is no position of its list: a position counts from the front, and at most one past the end")
            items[key:key + 1] = [value]
        state["written"].add(place)
    for place in frame.get("del", []):
        obj, key = place_parts(place)
        if obj is None:
            owner(stack, key)["names"].pop(key, None)
        elif heap[obj]["kind"] == "object":
            heap[obj]["fields"].pop(key, None)
        elif heap[obj]["kind"] == "map":
            heap[obj]["entries"][:] = [e for e in heap[obj]["entries"] if e[0] != key]
        elif heap[obj]["kind"] == "set":
            heap[obj]["items"][:] = [m for m in heap[obj]["items"] if m != key]
        else:
            del heap[obj]["items"][key:]
    if "loop" in frame:   # a pass of one loop starts, and every loop written after it is no longer in progress
        which = frame.get("of", 0)
        stack[-1]["loops"] = {n: at for n, at in stack[-1].get("loops", {}).items() if n < which} | {which: frame["loop"]}
        stack[-1]["loop"] = frame["loop"]
    if "exit" in frame:
        state["calls"][stack[-1]["call"]]["out"] = frame["exit"]
        state["leaving"] = 1


def followed(state, fn):
    """The calls on the stack that a run follows: figure.json, steps.follows."""
    return [scope for i, scope in enumerate(state["stack"]) if (scope["fn"] == fn if fn else i == 0)]


def name_at(state, name):
    """A variable, in the innermost call that has it."""
    for scope in reversed(state["stack"]):
        if name in scope["names"]:
            return scope["names"][name]
    raise KeyError(name)


def reach(state, names):
    """The ids of every list, map, set and object reached from these variables."""
    seen, queue = set(), [scope["names"].get(n) for scope in state["stack"] for n in names]
    while queue:
        value = queue.pop()
        if isinstance(value, dict) and value["$"] in state["heap"] and value["$"] not in seen:
            seen.add(value["$"])
            obj = state["heap"][value["$"]]
            queue += obj.get("items", []) + [v for _, v in obj.get("entries", [])] + list(obj.get("fields", {}).values())
    return seen


def step_frames(trace, run):
    """The frames of each step of a run stepped by loop, call or line, by number from the start: step 0 holds the frames
    before the first step, and step k the frames from the one after step k-1's last through its own last (figure.json
    steps.start). Each is a range of frame numbers."""
    steps = replay(trace, run)
    out, upto = [], 0
    for step in steps:
        out.append(range(upto, upto + step["frames"]))
        upto += step["frames"]
    return out


def replay(trace, run):
    """The state at each step of a run, by figure.json's step rules. Step 0 is the start; run is a figure's data.run. Each step
    also says how many frames it ran (frames)."""
    kind, frames, fn = run["steps"], trace["frames"], run.get("fn")
    # Where the stack stands at each frame: which call it runs in, whether the run follows that call, and where each call ends.
    stack, runs_in, follows, ends_at, leaving = [], [], [], {}, 0
    for i, frame in enumerate(frames):
        del stack[len(stack) - leaving:]
        leaving = 0
        if "enter" in frame:
            stack.append((i, frame["enter"]["fn"]))
        runs_in.append(stack[-1][0] if stack else None)
        follows.append(bool(stack) and (stack[-1][1] == fn if fn else len(stack) == 1))
        if "exit" in frame and stack:
            ends_at[stack[-1][0]], leaving = i, 1
    if kind == "loop":
        starts = [i for i, f in enumerate(frames) if "loop" in f and follows[i] and run.get("loop", f.get("of", 0)) == f.get("of", 0)]
    elif kind == "call":
        starts = [i for i, f in enumerate(frames) if "enter" in f and follows[i]]
    else:
        starts = []
    last = len(frames) - 1

    def outer(at, upto):
        """A pass of one loop also ends before the next pass of a loop written before it in the same call."""
        if kind != "loop" or run.get("loop") is None:
            return upto
        for j in range(at + 1, upto + 1):
            if "loop" in frames[j] and runs_in[j] == runs_in[at] and frames[j].get("of", 0) < frames[at].get("of", 0):
                return j - 1
        return upto

    ends = {outer(at, min(nxt - 1, ends_at.get(runs_in[at], last))) for at, nxt in zip(starts, starts[1:])} | ({last} if starts else set())
    if kind == "line":
        ends = set(range(len(frames)))
    # By line the walk opens on the first frame; by change at its first watched write, so the start shows every frame before it.
    opens = (starts[0] if starts else len(frames)) if kind in ("loop", "call") else -1 if kind == "change" else 0
    state = {"stack": [], "heap": {}, "calls": [], "leaving": 0, "written": set(), "wrote": set(), "read": set(), "frames": 0}
    steps = []

    def keep():
        steps.append(copy.deepcopy(state))
        state["wrote"], state["read"], state["frames"] = set(), set(), 0

    for i, frame in enumerate(frames):
        body = frame
        if i == opens:
            if kind == "loop" and "enter" in frame:   # the start shows the call's arguments, not an empty board
                apply_frame(state, {k: v for k, v in frame.items() if k in ("line", "enter", "new")})
                body = {k: v for k, v in frame.items() if k not in ("enter", "new")}
            keep()
        before = reach(state, run["watch"]) if kind == "change" else set()
        was = copy.deepcopy(state) if kind == "change" and not steps else None
        apply_frame(state, body)
        state["frames"] += 1
        places = list(frame.get("set", {}))
        state["wrote"] |= set(places)
        state["read"] |= set(frame.get("read", []))
        if kind == "change":
            inside = before | reach(state, run["watch"])
            if any(p in run["watch"] or place_parts(p)[0] in inside for p in places):
                if was is not None:
                    steps.append(was)
                    state["wrote"], state["read"], state["frames"] = set(places), set(frame.get("read", [])), 1
                keep()
        elif i in ends and i >= opens:
            keep()
    if opens == len(frames) or not steps:
        keep()
    for k, step in enumerate(steps):   # what a placeholder needs beyond the state: the run, the step's number, the step before
        step.update(run=run, step=k, was=steps[k - 1] if k else None)
    return steps


def calls_tree(state, fn=None):
    """{{run.$calls}}: the calls of the followed function so far, each under the nearest such call that made it."""
    mine = [i for i, call in enumerate(state["calls"]) if (call["fn"] == fn if fn else call["parent"] is None)]
    nodes = {i: {**state["calls"][i]["args"], "$call": state["calls"][i]["text"], **({"$out": state["calls"][i]["out"]} if "out" in state["calls"][i] else {}), "$kids": [],
                 "$by": dict(state["calls"][i].get("by", {}))} for i in mine}
    roots = []
    for i in mine:
        up = state["calls"][i]["parent"]
        while up is not None and up not in nodes:
            up = state["calls"][up]["parent"]
        (nodes[up]["$kids"] if up is not None else roots).append(nodes[i])
    return roots


def follow(state, value, steps, ref=""):
    """A path from a value: a pointer into the run's heap, or a value at hand. KeyError if it leads nowhere."""
    try:
        for step in steps:
            pointer = isinstance(value, dict) and value.get("$") in state["heap"]
            if step in ("$len", "$last"):
                obj = state["heap"][value["$"]] if pointer else value
                size = len(obj if not pointer else obj.get("items", obj.get("entries", obj.get("fields", obj))))
                value = size if step == "$len" else size - 1
                continue
            key = json.loads(step[1:-1]) if step[0] == "[" and not re.match(r"\[[A-Za-z_.]", step) else name_at(state, step[1:-1]) if step[0] == "[" else step
            if not pointer:   # a value at hand: an argument of the test, an expected answer, a call of the tree of calls
                value = value[key]
                continue
            obj = state["heap"][value["$"]]
            if obj["kind"] == "object":
                value = obj["fields"][key]
            elif obj["kind"] == "map":
                value = next(v for k, v in obj["entries"] if k == key)
            elif isinstance(key, bool) or not isinstance(key, int) or not -len(obj["items"]) <= key < len(obj["items"]):
                raise KeyError(ref)
            else:
                value = obj["items"][key]
        return value
    except (KeyError, IndexError, StopIteration, TypeError, ValueError):
        raise KeyError(ref) from None


def value_at(state, ref, test=None):
    """What a placeholder reads at a step: a number, a text, or a pointer to a list, map or object. KeyError if it has no value yet.
    A place looked up by the item of a from, [.], belongs to the engine and is not read here."""
    parts = re.findall(STEP, ref)
    scope, rest = parts[0], parts[1:]
    if scope == "was":
        if state.get("was") is None:
            raise KeyError(ref)
        return value_at(state["was"], "run" + ref[3:], test)
    try:
        if scope == "out":
            value = test["expected"]
        elif scope == "in":
            value, rest = test["args"][rest[0]], rest[1:]
        elif scope == "given":
            value, rest = test["given"][rest[0]], rest[1:]
        else:
            name, rest = rest[0], rest[1:]
            fn = (state.get("run") or {}).get("fn")
            mine = [c for c in state["calls"] if (c["fn"] == fn if fn else c["parent"] is None)]
            if name == "$step":
                value = state["step"]
            elif name == "$steps":
                value = list(range(1, state["step"] + 1))
            elif name == "$loop":   # the pass in progress, or with a position the pass of that loop of the function
                scope = followed(state, fn)[-1]
                if rest and re.fullmatch(r"\[\d+\]", rest[0]):
                    value, rest = scope["loops"][int(rest[0][1:-1])], rest[1:]
                else:
                    value = scope["loop"]
            elif name == "$call":
                value = mine[-1]["text"]
            elif name == "$out":
                value = mine[-1]["out"]
            elif name == "$calls":
                value = calls_tree(state, fn)
            else:
                value = name_at(state, name)
    except (KeyError, IndexError, TypeError):
        raise KeyError(ref) from None
    return follow(state, value, rest, ref)


def plain(state, value, depth=8):
    """A value with its pointers followed, for comparing: lists and sets as lists, maps and objects as maps."""
    if isinstance(value, list):
        return [plain(state, v, depth) for v in value]
    if not isinstance(value, dict) or depth == 0:
        return value
    if "$" not in value:
        return {k: plain(state, v, depth - 1) for k, v in value.items()}
    if value["$"] in ("inf", "-inf"):
        return float(value["$"])
    obj = state["heap"][value["$"]]
    if obj["kind"] == "object":
        return {k: plain(state, v, depth - 1) for k, v in obj["fields"].items()}
    if obj["kind"] == "map":
        return {str(k): plain(state, v, depth - 1) for k, v in obj["entries"]}
    return [plain(state, v, depth - 1) for v in obj["items"]]


def shown(state, value, infinity=None):
    """A value as a text: figure.json, placeholders.shown."""
    value = plain(state, value) if state else value
    if value is None:
        return ""
    if isinstance(value, bool):
        return "true" if value else "false"
    if isinstance(value, (int, float)):
        if infinity is not None and value == infinity:
            return "∞" if value > 0 else "-∞"
        return number_text(value)
    if isinstance(value, list):
        return "[" + ", ".join(shown(None, v, infinity) for v in value) + "]"
    if isinstance(value, dict):
        return "{" + ", ".join(f"{k}: {shown(None, v, infinity)}" for k, v in value.items()) + "}"
    return str(value)


def number_text(value):
    """A number as a text (figure.json placeholders.shown): the shortest digits that read back as the same number,
    in positional form and never with an exponent. A whole number of any size is an integer, minus zero is 0, NaN is empty and
    infinity keeps types.json's sign."""
    if isinstance(value, int):
        return str(value)
    if value != value:
        return ""
    if value in (float("inf"), float("-inf")):
        return "∞" if value > 0 else "-∞"
    if value == int(value):
        return str(int(value))
    return format(Decimal(repr(value)), "f")


def estimate_text(value, grouped=False):
    """An estimate as a text (figure.json placeholders.estimates): number_text, with a whole part of five digits or more
    grouped in threes by commas, and of four when the figure shows a grouped estimate (grouped). Anything but a finite
    number is shown as number_text shows it."""
    text = number_text(value) if isinstance(value, (int, float)) and not isinstance(value, bool) else None
    if text is None or not re.fullmatch(r"-?[0-9]+(?:\.[0-9]+)?", text):
        return text
    sign, rest = ("-", text[1:]) if text.startswith("-") else ("", text)
    whole, dot, fraction = rest.partition(".")
    if len(whole) >= (4 if grouped else 5):
        whole = re.sub(r"(?<=[0-9])(?=(?:[0-9]{3})+$)", ",", whole)
    return sign + whole + dot + fraction


def history(steps, upto, ref, test=None):
    """What a from with as: history holds at a step: the value at the end of each step so far, None where there was none."""
    out = []
    for step in steps[1:upto + 1]:
        try:
            out.append(plain(step, value_at(step, ref, test)))
        except KeyError:
            out.append(None)
    return out


def holds(state, when, test=None):
    """Whether a mark's when holds at a step: figure.json, steps.when."""
    try:
        left, right = (value_at(state, refs(when[side])[0], test) for side in ("left", "right"))
    except KeyError:
        return False
    if when["is"] == "in" and value_kind(state, left) == "object":   # an object is in a collection when the collection holds that object
        return value_kind(state, right) in ("list", "set") and left in state["heap"][right["$"]]["items"]
    if not (isinstance(left, dict) and isinstance(right, dict)):   # two objects are equal when they are the same object
        left, right = plain(state, left), plain(state, right)
    return compares(left, when["is"], right)


def compares(left, how, right):
    """One of closed.compare. Two numbers compare as numbers and two texts as texts; anything else only with eq and ne. in holds
    when the right side is a list, a set, a map or a text and the left side is one of its items, its keys or its characters."""
    if how == "in":
        if isinstance(right, str):
            return isinstance(left, str) and len(left) == 1 and left in right
        if isinstance(right, dict):
            return any(key == left or key == shown(None, left) for key in right)
        return isinstance(right, list) and any(item == left for item in right)
    if how in ("eq", "ne"):
        return (left == right) == (how == "eq")
    if not (is_number(left) and is_number(right) or isinstance(left, str) and isinstance(right, str)):
        return False
    return {"lt": left < right, "gt": left > right, "le": left <= right, "ge": left >= right}[how]


def held(state, value):
    """The items a value holds, each with its key: of a list, a set, a map or a text, and the numbers from 1 up to a whole number.
    Any other value is one item."""
    if is_number(value) and (isinstance(value, int) or value.is_integer()) and value >= 0:
        return [(i, i + 1) for i in range(min(int(value), MOST_PARTS + 1))]
    if isinstance(value, dict) and value.get("$") in state["heap"]:
        obj = state["heap"][value["$"]]
        if obj["kind"] == "map":
            return [(k, v) for k, v in obj["entries"]]
        return [(None, value)] if obj["kind"] == "object" else list(enumerate(obj["items"]))
    if isinstance(value, dict):
        return list(value.items())
    return list(enumerate(value)) if isinstance(value, (list, str)) else [(None, value)]


def items_at(state, spec, test=None):
    """The items a from makes parts of at a step, each with the key it was reached by: figure.json, builder. KeyError if its data has no value yet."""
    holds = lambda v: isinstance(v, list) or isinstance(v, dict) and (value_kind(state, v) in ("list", "set", "map") or "$" not in v)
    thing = lambda v: isinstance(v, (list, dict)) and not (isinstance(v, dict) and v.get("$") in ("inf", "-inf"))
    root = value_at(state, refs(spec.get("each") or spec["root"])[0], test)
    queue = held(state, root) if "each" in spec or isinstance(root, list) or value_kind(state, root) == "list" else [(None, root)]
    try:
        stop = value_at(state, refs(spec["stop"])[0], test) if "stop" in spec else None
    except KeyError:
        stop = None
    out, seen = [], set()
    while queue and len(out) <= MOST_PARTS:   # one past the most a list holds is enough to say too-many
        key, item = queue.pop(0)
        mark = item["$"] if isinstance(item, dict) and "$" in item else id(item) if thing(item) else None
        if mark is not None and mark in seen or stop is not None and item == stop:
            continue
        seen.add(mark)
        out.append((key, item))
        for link in spec.get("links", []):
            if link.get("arrow") or link.get("back"):
                continue
            try:
                target = follow(state, item, item_steps(link["at"]))
            except KeyError:
                continue
            queue += [(k, v) for k, v in (held(state, target) if holds(target) else [(None, target)]) if thing(v)]
    return out


def value_kind(state, value):
    return state["heap"][value["$"]]["kind"] if isinstance(value, dict) and value.get("$") in state["heap"] else None


def item_read(state, key, at, item, steps):
    """A place of one item of a from. KeyError if the item has none."""
    if steps and steps[0] in ("$key", "$at"):
        return follow(state, key if steps[0] == "$key" else at, steps[1:])
    return follow(state, item, steps)


def builders(node, where=""):
    """Every from of a figure or a scene, with where it is."""
    if isinstance(node, dict):
        for key, value in node.items():
            at = f"{where}.{key}" if where else key
            if key == "from" and isinstance(value, dict):
                yield at, value
            else:
                yield from builders(value, at)
    elif isinstance(node, list):
        for i, value in enumerate(node):
            yield from builders(value, f"{where}[{i}]")


def parts_touched(fig, state, places):
    """The addresses of the parts made from these places, for every from over a list or a map of the run: figure.json's $wrote and $read."""
    out = set()
    holders = [(None, fig["grid"])] if fig["form"] == "grid" else [(s.get("id"), s) for s in fig.get("row", {}).get("strips", []) + fig.get("chart", {}).get("series", []) + fig.get("chart", {}).get("bands", [])]
    for name, holder in holders:
        ref = refs(holder.get("from", {}).get("each", ""))
        if not ref or not ref[0].startswith("run.") or ref[0].startswith("run.$steps"):
            continue
        try:
            root = value_at(state, ref[0])
        except KeyError:
            continue
        if not isinstance(root, dict) or root["$"] not in state["heap"]:
            continue
        obj = state["heap"][root["$"]]
        if obj["kind"] == "object":
            continue   # one object: its parts are known by their objects, which the engine follows
        slots = obj["items"] if "items" in obj else [v for _, v in obj["entries"]]
        keys = range(len(slots)) if obj["kind"] == "list" else obj["items"] if "items" in obj else [k for k, _ in obj["entries"]]
        for i, (key, item) in enumerate(zip(keys, slots)):
            # A part made from a key of a map answers by its place among the entries, as a list's does by its index: a key
            # is a name, never a position (steps.wrote).
            if f"{root['$']}[{json.dumps(key, separators=(',', ':'))}]" in places:
                out.add(f"{name}.{i}" if name else str(i))
            if isinstance(item, dict):
                for place in places:
                    owner_id, inside = place_parts(place)
                    if owner_id == item.get("$"):
                        out.add(f"{i}/{inside}" if fig["form"] == "grid" else f"{name}.{i}" if name else str(i))
    return sorted(out)


def kept(fig, steps, upto, word):
    """What a mark at $wrote or $read with keep is on at a step: the parts of every step so far. A figure with no such mark
    keeps nothing (figure.json steps.keep)."""
    if not any(m.get("keep") and f"${word}" in m["at"] for m in fig.get("marks", [])):
        return []
    return sorted({part for step in steps[1:upto + 1] for part in parts_touched(fig, step, step[word])})


def runs_in(trace):
    """For each frame, the function of the call it runs in and the number of that call (from 0, in the order calls start)."""
    stack, out, leaving, n = [], [], 0, 0
    for frame in trace["frames"]:
        del stack[len(stack) - leaving:]
        leaving = 0
        if "enter" in frame:
            stack.append((frame["enter"]["fn"], n))
            n += 1
        out.append(stack[-1] if stack else (None, None))
        if "exit" in frame and stack:
            leaving = 1
    return out


def entered(trace):
    """How often each function is entered, in the order each is first entered."""
    out = {}
    for frame in trace["frames"]:
        if "enter" in frame:
            out[frame["enter"]["fn"]] = out.get(frame["enter"]["fn"], 0) + 1
    return out


def bottom_calls(trace):
    """How many calls the test makes: the frames that enter with nothing under them (formats/figure.json steps.choose)."""
    depth, leaving, n = 0, 0, 0
    for frame in trace["frames"]:
        depth -= leaving
        leaving = 0
        if "enter" in frame:
            n += depth == 0
            depth += 1
        if "exit" in frame and depth:
            leaving = 1
    return n


def class_run(trace):
    """A class's run: its test makes two calls or more, the constructor and the methods it calls. A function's trace holds one."""
    return bottom_calls(trace) >= 2


def choose_steps(trace, least=2):
    """figure.json steps.choose: how a run of this solution is stepped, as a run's walk ({steps, loop} or {steps, fn}), or None
    when the solution is not stepped. trace is the solution's trace on its first public example. F is the function the test
    calls, the first entered; its loops are the loop numbers its passes carry, in the order written. least is 1 for the
    learner's own code (steps.yours), which may be stepped through a single pass."""
    calls = entered(trace)
    if not calls:
        return None
    if class_run(trace):
        candidates = [{"steps": "call"}]   # a step for each call the test makes
    else:
        f = next(iter(calls))
        where = runs_in(trace)
        loops = sorted({frame.get("of", 0) for frame, (fn, _) in zip(trace["frames"], where) if "loop" in frame and fn == f})
        candidates = [{"steps": "loop", "loop": k} for k in loops] + ([{"steps": "loop"}] if loops else [])
        if calls[f] > 1:
            candidates.append({"steps": "call", "fn": f})
        others = sorted(((n, -i, g) for i, (g, n) in enumerate(calls.items()) if g != f), reverse=True)
        if others and others[0][0] >= 2:
            candidates.append({"steps": "call", "fn": others[0][2]})
    teach, most = LIMITS["teach"]["lesson"], LIMITS["steps"]["lesson"]
    counted = [(walk, len(replay(trace, walk)) - 1) for walk in candidates]
    for walk, n in counted:
        if 2 <= n <= teach:
            return walk
    longer = [(n, i, walk) for i, (walk, n) in enumerate(counted) if teach < n <= most]
    if longer:
        return min(longer, key=lambda x: x[:2])[2]
    return next((walk for walk, n in counted if least <= n < 2), None)


def run_problems(doc, trace, context=None):
    """What only a replay can tell about a stored figure: the trace is whole, and every run name, watched name, bare address and
    path of a from has a value at some step. The build runs this on every trace a figure names (figure.json, placeholders.unbound)."""
    run, out = doc["data"]["run"], []
    errors = sorted(jsonschema.Draft202012Validator(TRACE).iter_errors(trace), key=lambda e: list(map(str, e.absolute_path)))
    if errors:
        return [("bad-format", "/".join(map(str, e.absolute_path)), e.message[:160]) for e in errors[:5]]
    try:
        steps = replay(trace, run)
    except (ValueError, KeyError, IndexError, TypeError) as error:
        return [("bad-format", "frames", f"the trace does not replay: {error}")]
    test = (context or {}).get("tests", {}).get(trace["test"])
    fn = run.get("fn")
    if fn and not any(f.get("enter", {}).get("fn") == fn for f in trace["frames"]):
        out.append(("unbound-name", "data.run.fn", f"the run never calls {fn}"))
    if run["steps"] in ("loop", "call") and len(steps) < 2:
        out.append(("unbound-name", "data.run.steps", f"the run has no {run['steps']} to step by"))

    def ever(ref):
        if "[." in ref:
            ref = ref[:ref.index("[.")]   # the item of a from is the engine's: the path up to it must still read
        for step in steps:
            try:
                return [value_at(step, ref, test)]
            except KeyError:
                pass
        return []

    for name in run.get("watch", []):
        if not ever(f"run.{name}"):
            out.append(("unbound-name", "data.run.watch", f"no step of the run has a variable named {name}"))
    for at, text in list(strings({k: v for k, v in doc.items() if k != "data"})) + [("data.run.infinity", run.get("infinity", ""))]:
        for ref in refs(text):
            if ref.startswith(("run.", "was.")) and PLACEHOLDER.match(ref) and not ever("run." + ref[4:]):
                out.append(("unbound-name", at, f"no step of the run gives {{{{{ref}}}}} a value: nothing in the trace has that name"))
    # Every path of a from over the run reads something in some item at some step.
    for at, spec in builders({k: v for k, v in doc.items() if k != "data"}):
        ref = (refs(spec.get("each") or spec.get("root") or "") or [""])[0]
        if not ref.startswith(("run.", "was.")) or not PLACEHOLDER.match(ref):
            continue
        paths = builder_paths(spec)
        if ref.startswith("run.$steps"):   # an item is a step, and a place of it is a variable of the run at that step
            unread = [(field, written) for field, path, written in paths if path and path[0][0] not in "$[" and not ever("run." + path[0] + "".join(s if s[0] == "[" else "." + s for s in path[1:]))]
        else:
            unread, met, most = list(range(len(paths))), False, 0
            for step in steps:
                try:
                    items = items_at(step, spec, test)
                except KeyError:
                    continue
                met, most = met or bool(items), max(most, len(items))
                for n in list(unread):
                    for i, (key, item) in enumerate(items):
                        try:
                            item_read(step, key, i, item, paths[n][1])
                            unread.remove(n)
                            break
                        except KeyError:
                            pass
            unread = [(paths[n][0], paths[n][2]) for n in unread] if met else []
            if most > MOST_PARTS:
                out.append(("too-many", at, f"{{{{{ref}}}}} makes more than {MOST_PARTS} parts at some step, and no list of a figure holds more: use a smaller input"))
        for field, written in unread:
            out.append(("unbound-name", at, f"{field}: {written} reads nothing in any item of {{{{{ref}}}}} at any step of the run"))
    # A placeholder alone as an address must be an object of the run, or a node's name in a network made from data.
    figures = doc.get("figures", [doc])
    marks = [(f"marks[{i}]", m) for i, m in enumerate(doc.get("marks", []))] + [(f"figures[{j}].marks[{i}]", m) for j, fig in enumerate(doc.get("figures", [])) for i, m in enumerate(fig.get("marks", []))]
    for where, mark in marks:
        for address in mark["at"] + ([mark["to"]] if "to" in mark else []):
            alone = re.fullmatch(r"(?:[a-z][a-z0-9-]*:)?\{\{(run\.[^{}]+)\}\}", address)
            if alone and not any("from" in fig.get("network", {}) for fig in figures):
                values = [v for step in steps for v in ever_at(step, alone.group(1), test)]
                if values and not any(isinstance(v, dict) for v in values):
                    out.append(("bad-target", where, f"{address} alone must be an object of the run; a position names its list, as in strip.{address}"))
    return out


def ever_at(step, ref, test):
    try:
        return [value_at(step, ref, test)]
    except KeyError:
        return []
