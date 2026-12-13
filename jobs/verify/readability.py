"""Gate 2: the lines that read hardest in a design question's explanation, listed so a writer can fix them. No score.

    python readability.py <question-id> [...] [--catalog=DIR]

Reads solution.md and the spoken lines of lesson.yaml (frame, ask, hint, what each beat says) of a question written as a
story, or chapter.html of one still written as a chapter. It lists, per question (docs/writing-solutions.md, Words):

  - sentences over 30 words, and the longest ones when more than one in ten has 22 words or more, or the average is over 16;
  - paragraphs over 4 sentences or 70 words;
  - paragraphs that show more than 2 numbers, and the core's numbers when it shows more than 15;
  - steps that bring in more than one new term (a bold first use, or a term of terms.yaml taught there);
  - the phrases that make text sound machine-written, and em dashes;
  - runs of four or more nouns in a row (a guess: four words in a row that aren't small words, verbs or adverbs).

It exits 1 when it lists anything, so it can stand as a gate; it is not part of `local.sh check`.
"""
import re
import sys
from pathlib import Path

import yaml

sys.path.insert(0, str(Path(__file__).resolve().parent))
import story_markdown as md  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
CAT = Path(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--catalog=")), ROOT / "catalog"))

LONG, MOST, AVERAGE, SHARE = 30, 22, 16, 0.10
PARA_SENTENCES, PARA_WORDS, PARA_NUMBERS, CORE_NUMBERS = 4, 70, 2, 15
# The cut list (docs/writing-solutions.md, "Cut what makes text sound machine-written").
CUT = ["it's worth noting", "it is worth noting", "worth noting", "in summary", "in conclusion", "let's dive in", "dive in", "let's dive",
       "robust", "seamless", "seamlessly", "crucial", "crucially", "leverage", "leverages", "delve", "delves", "powerful",
       "typically", "it's important to note", "importantly", "in today's", "game-changer", "at its core", "a testament to"]
NOT_JUST = re.compile(r"\bnot (?:just|only|merely)\b[^.]*\bbut\b", re.I)
SMALL = set("""a an the this that these those it its it's they them their there here we you our your i he she his her who whom
whose which what when where why how and or but nor so yet if then than as of in on at by for to from with without into onto
over under about after before between through during per each every any all some no not none one two three both either
neither more most less least many much few such same other another own only also too very just even still again ever
never always often is are was were be been being am do does did done has have had having can could will would shall
should may might must let lets get gets got make makes made keep keeps kept take takes took give gives gave go goes went
say says said see sees saw show shows shown add adds added read reads write writes send sends sent need needs come comes
put puts run runs use uses used lands land holds hold count counts ask asks tell tells find finds work works fit fits
up down out off away back now later once twice yes""".split())
WORD = re.compile(r"[A-Za-z][A-Za-z'’-]*")


def sentences(text):
    text = re.sub(r"\s+", " ", text).strip()
    parts = re.split(r"(?<=[.!?])\s+(?=[\"'“(]?[A-Z0-9])", text)
    return [p for p in parts if WORD.search(p)]


def words(text):
    return re.findall(r"[\w'’-]+", text)


def is_small(word):
    w = word.lower().strip("'’")
    return w in SMALL or w.endswith("ly") or w.endswith("ing") or w.endswith("ed") or w.isdigit() or len(w) <= 2


def noun_stacks(text):
    toks = WORD.findall(text)
    out, run = [], []
    for tok in toks + ["."]:
        if tok != "." and not is_small(tok) and tok[0].islower():
            run.append(tok)
            continue
        if len(run) >= 4:
            out.append(" ".join(run))
        run = []
    return out


def paragraphs_of_story(folder):
    """[(where, text, section kind, numbers it names)] for solution.md, and the spoken lines of lesson.yaml."""
    out = []
    sections, _ = md.parse((folder / "solution.md").read_text())
    core = True
    for s in sections:
        if s["id"] == "go-deeper":
            core = False
        for b in s["blocks"]:
            for t in md.block_texts(b) if b["kind"] in ("p", "ul", "ol", "think", "know") else []:
                out.append((f"solution.md {s['id']} line {b['line']}", t, "core" if core else "deeper"))
    lesson = folder / "lesson.yaml"
    if lesson.exists():
        doc = yaml.safe_load(lesson.read_text()) or {}
        for st in doc.get("steps") or []:
            for key in ("frame", "ask", "hint"):
                if st.get(key):
                    out.append((f"lesson.yaml {st['step']} {key}", st[key], "lesson"))
            for k, beat in enumerate(st.get("beats") or []):
                out.append((f"lesson.yaml {st['step']} beat {k + 1}", beat["say"], "lesson"))
        for k, beat in enumerate(doc.get("recap") or []):
            out.append((f"lesson.yaml recap beat {k + 1}", beat["say"], "lesson"))
    return out, sections


def paragraphs_of_chapter(folder):
    html = (folder / "chapter.html").read_text()
    html = re.sub(r"<(figure|table|pre|svg)\b.*?</\1>", " ", html, flags=re.S)
    out = []
    for m in re.finditer(r"<(p|li)\b[^>]*>(.*?)</\1>", html, flags=re.S):
        out.append((f"chapter.html line {html[:m.start()].count(chr(10)) + 1}", re.sub(r"<[^>]+>", "", m.group(2)), "core"))
    return out


def report(folder):
    """The lines to fix, as text lines; [] when nothing is listed."""
    story = (folder / "outline.yaml").exists()
    if story:
        paras, sections = paragraphs_of_story(folder)
    elif (folder / "chapter.html").exists():
        paras, sections = paragraphs_of_chapter(folder), []
    else:
        return []
    lines = []

    def heard(t):
        # A number reads as one word: "2M views/s" is two, but a reader takes it in at once.
        return md.plain(md.NUMBER.sub("N", t))

    all_sentences = [(w, s) for w, t, _ in paras for s in sentences(heard(t))]
    lengths = [len(words(s)) for _, s in all_sentences]
    long = [(w, s) for w, s in all_sentences if len(words(s)) > LONG]
    if long:
        lines.append(f"sentences over {LONG} words:")
        lines += [f"  {w}: ({len(words(s))}) {s}" for w, s in long]
    if lengths:
        over = sum(n >= MOST for n in lengths)
        avg = sum(lengths) / len(lengths)
        if over > SHARE * len(lengths) or avg > AVERAGE:
            why = []
            if over > SHARE * len(lengths):
                why.append(f"{over} of {len(lengths)} sentences have {MOST} words or more, and at most one in ten may")
            if avg > AVERAGE:
                why.append(f"sentences run {avg:.1f} words on average, and about 14 reads best")
            lines.append("; ".join(why) + ". The longest:")
            worst = sorted(((len(words(s)), w, s) for w, s in all_sentences if len(words(s)) >= MOST and len(words(s)) <= LONG), reverse=True)
            lines += [f"  {w}: ({n}) {s}" for n, w, s in worst[:10]]
    big = []
    crowded = []
    for w, t, kind in paras:
        n_sent, n_words = len(sentences(heard(t))), len(words(heard(t)))
        if n_sent > PARA_SENTENCES or n_words > PARA_WORDS:
            big.append(f"  {w}: {n_sent} sentences, {n_words} words: {heard(t)[:90]}…")
        # A clock time (10:05, 10:06:10) is one number.
        nums = md.NUMBER.findall(t) + re.findall(r"(?<![\w.:])\d{1,2}(?::\d\d)+(?![\d:])|(?<![\w.:])\d[\d,.]*\s?(?:%|[KMBT]\b)?",
                                                 md.NUMBER.sub("", t))
        if len(nums) > PARA_NUMBERS and kind != "lesson":
            crowded.append(f"  {w}: {len(nums)} numbers: {md.plain(t)[:90]}…")
    if big:
        lines.append(f"paragraphs over {PARA_SENTENCES} sentences or {PARA_WORDS} words:")
        lines += big
    if crowded:
        lines.append(f"paragraphs with more than {PARA_NUMBERS} numbers:")
        lines += crowded
    if story:
        core = sorted({n for w, t, kind in paras if kind == "core" and not w.startswith("solution.md numbers ")
                       for n in md.NUMBER.findall(t)})
        if len(core) > CORE_NUMBERS:
            lines.append(f"the core shows {len(core)} different numbers; keep those that decide something: {', '.join(core)}")
        terms_file = folder / "terms.yaml"
        taught = {}
        if terms_file.exists():
            for t in (yaml.safe_load(terms_file.read_text()) or {}).get("terms") or []:
                taught.setdefault(t["step"], set()).add(t["name"].lower())
        for s in sections:
            if s.get("level") != 2 or not s["title"].startswith("Step "):
                continue
            bold = {m.lower() for b in s["blocks"] for t in md.block_texts(b) for m in md.BOLD.findall(t)}
            new = bold | taught.get(s["id"], set())
            if len(new) > 1:
                lines.append(f"solution.md {s['id']}: brings in {len(new)} new terms ({', '.join(sorted(new))}); one per step")
    phrases = []
    for w, t, _ in paras:
        low = md.plain(t).lower()
        for c in CUT:
            if re.search(rf"(?<![\w-]){re.escape(c)}(?![\w-])", low):
                phrases.append(f"  {w}: '{c}'")
        if NOT_JUST.search(low):
            phrases.append(f"  {w}: 'not just … but'")
        if "—" in t:
            phrases.append(f"  {w}: an em dash")
        for stack in noun_stacks(md.plain(md.NUMBER.sub("N", t))):
            phrases.append(f"  {w}: nouns stacked: '{stack}'")
    if phrases:
        lines.append("phrases to cut or rewrite:")
        lines += phrases
    return lines


def folders(ids):
    sd = CAT / "questions/system-design"
    found = {p.name: p for t in sd.iterdir() if t.is_dir() for p in t.iterdir() if p.is_dir()}
    missing = [i for i in ids if i not in found and not Path(i).is_dir()]
    if missing:
        raise SystemExit(f"no design question {', '.join(missing)}")
    return [Path(i) if Path(i).is_dir() else found[i] for i in ids]


def main():
    ids = [a for a in sys.argv[1:] if not a.startswith("--")]
    if not ids:
        raise SystemExit(__doc__.strip().split("\n\n")[1])
    listed = False
    for folder in folders(ids):
        lines = report(folder)
        print(f"{folder.name}: {'nothing to fix' if not lines else ''}".rstrip())
        for line in lines:
            print(f"  {line}")
        listed |= bool(lines)
    sys.exit(1 if listed else 0)


if __name__ == "__main__":
    main()
