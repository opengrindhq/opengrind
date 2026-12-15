"""A Build question written as a story: what its blueprint and reference add to the story's checks and build (story.py), and
what the Build rooms read, made from the same files.

    Blueprint(b, projects)               build.yaml and the reference, as story.problems and story.build take them
    chapter(story, steps, b, topics)     the chapter of each format: the round's checks, then each section the format shows
    dossier(f, story, blueprint, figs)   what Interview and Learn read, from interview, lesson, practice and terms

docs/catalog-format.md says what each file holds and docs/writing-solutions.md how to write them.
"""
import re

import lld_chapter
import question_figures as qf
import story as st
import written_figures as written
from lld_chapter import CODING_LENGTH

MACHINE_CODING = ["machine-coding"]
WHOLE_MAP = qf.CLASSES + qf.MAP
# A name of two or more capitalised words joined (SpotPicker): written for a room, it must be a class the reader can find.
CLASS_LIKE = re.compile(r"\b[A-Z][a-z0-9]+(?:[A-Z][a-z0-9]+)+\b")
# The same line the apps give a system design story's interviewer.
NO_ANSWERS = ("Give no answer of theirs away: a good answer, a fix, a class or a rule below is for judging and pushing, never to say. "
              "When they are stuck, ask a smaller question; never name the class or the pattern. Quote back only what they said.")


class Blueprint:
    def __init__(self, b, projects, statement=""):
        self.b = b
        self.statement = statement
        self.ref = lld_chapter.read_reference(projects)
        self.context = qf.build_context(b)
        self.stages = [s["id"] for s in b["stages"]]
        self.twists = [t["id"] for t in b["twists"]]

    def code(self, name):
        found = lld_chapter.code_of(self.ref, name)
        if isinstance(found, str):
            raise ValueError(found)
        return self.twins(found)

    def twins(self, sources):
        return lld_chapter._code_html(sources).replace("</pre><pre", "</pre>\n<pre")   # a line apart in plain text too

    def timeplan(self):
        drawing = lld_chapter.timeplan(self.b, "sketch")
        return (f'<figure{written.figure_attrs(drawing)}><div class="plate">{drawing}</div>'
                f"<figcaption>Where the {CODING_LENGTH} minutes go</figcaption></figure>")

    def open_from_the_start(self, probe):
        return "twist" not in probe and probe.get("stage", self.stages[0]) == self.stages[0]

    def problems(self, folder, f, sections):
        """The rules of a Build question's story that the blueprint and the reference decide."""
        out = []

        def ok(cond, msg):
            if not cond:
                out.append(msg)

        outline = f["outline"]
        steps, deeper = outline["steps"], outline.get("go_deeper") or []
        page = (folder / "solution.md").read_text(encoding="utf-8")
        for x in steps + deeper:
            ok(x.get("stage", self.stages[0]) in self.stages, f"outline.yaml {x['id']}: stage {x.get('stage')} is no stage of build.yaml")
            ok("twist" not in x or x["twist"] in self.twists, f"outline.yaml {x['id']}: twist {x.get('twist')} is no twist of build.yaml")
            for fmt in x.get("formats") or []:
                ok(fmt in self.b["formats"], f"outline.yaml {x['id']}: {fmt} is no format of build.yaml")
        taken = [x["stage"] for x in steps if x.get("stage") in self.stages]
        for s in self.stages:
            ok(s in taken, f"outline.yaml: no step takes stage {s} (stage: {s})")
        ok([self.stages.index(s) for s in taken] == sorted(self.stages.index(s) for s in taken),
           f"outline.yaml: the steps take the stages out of build.yaml's order ({', '.join(self.stages)})")
        for t in self.twists:
            ok(any(x.get("twist") == t for x in steps + deeper), f"outline.yaml: no step or go_deeper section answers twist {t} (twist: {t})")

        formats = {g["id"]: g.get("formats") for g in deeper}
        for s in sections:
            for b in s["blocks"]:
                if b["kind"] == "reference":
                    found = lld_chapter.code_of(self.ref, b["name"])
                    ok(not isinstance(found, str), f"solution.md line {b['line']}: {{{{code: {b['name']}}}}}: {found}")
                elif b["kind"] == "timeplan":
                    ok(formats.get(s["id"]) == MACHINE_CODING,
                       f"solution.md line {b['line']}: {{{{timeplan}}}} goes in a go_deeper section whose formats are [machine-coding]")
        fig = next((x for x in (qf._doc(folder) or {}).get("figures") or [] if x["id"] == qf.CLASSES), None)
        ok(fig and fig["form"] == "network" and fig["network"].get("style") == "classes",
           f"figures.yaml: a Build question's growing map is the figure {qf.CLASSES}, a network of style classes")

        # A name the reader can't find in the code or on the page is a name that drifted.
        classes = set(self.ref["java"])
        known = classes | set(CLASS_LIKE.findall(page))
        for name in st.ROOMS + ("terms",):
            for where, text in st.strings(f[name] or {}):
                for word in sorted(set(CLASS_LIKE.findall(text)) - known):
                    out.append(f"{st.FILES[name]} {where}: {word} is neither a class of the reference nor a name solution.md uses")
        iv = f["interview"]
        if iv is not None:
            ok(iv.get("entities"), "interview.yaml entities: missing: the classes a candidate should find, each with its job")
            names = [e["class"] for e in iv.get("entities") or []]
            ok(len(set(names)) == len(names), "interview.yaml entities: a class is named twice")
            for name in names:
                ok(name in classes, f"interview.yaml entities: {name} is not a class of the Java reference")
            for i, p in enumerate(iv["probes"]):
                ok(p.get("stage", self.stages[0]) in self.stages, f"interview.yaml probes[{i}]: stage {p.get('stage')} is no stage of build.yaml")
                ok("twist" not in p or p["twist"] in self.twists, f"interview.yaml probes[{i}]: twist {p.get('twist')} is no twist of build.yaml")
            for i, w in enumerate(iv["wrong_roads"]):
                ok("case" in w and "ask" in w, f"interview.yaml wrong_roads[{i}]: needs case, what breaks it, and ask, a question that lets them find it")
            asked = {r["ask"].strip().lower() for r in self.b["requirements"]}
            for i, c in enumerate(iv["clarifications"]):
                ok(c["ask"].strip().lower() not in asked, f"interview.yaml clarifications[{i}]: {c['ask']!r} is a requirement's own question")
        out += self._held_back(f)
        return out

    def _held_back(self, f):
        """A held-back word isn't what the candidate reads from the start, and no hint gives away a later stage's or a twist's."""
        first, b, out = self.stages[0], self.b, []
        held = [t["name"] for t in f["terms"]["terms"] if t.get("held_back")]
        seen = " ".join([self.statement, b["scenario"]["opener"], b["scenario"]["brief"]] + [r["text"] for r in b["requirements"] if r["stage"] == first])
        out += [f"terms.yaml: '{name}' is in what the candidate reads from the start, so it can't be held back" for name in held if qf.held_in(seen, name)]
        later = " ".join([r["text"] for r in b["requirements"] if r["stage"] != first] + [s["title"] + " " + s["goal"] for s in b["stages"][1:]]
                         + [t["say"] for t in b["twists"]])
        for c in self.ladder(f["outline"], f["practice"]):
            for i, hint in enumerate(c["hints"]):
                out += [f"practice.yaml {c['id']} hints[{i}]: names '{name}', a later stage's or a twist's word"
                        for name in held if qf.held_in(later, name) and qf.held_in(hint, name)]
        return out

    def ladder(self, outline, practice):
        """The checkpoints whose hints an interviewer may give: not those of a twist."""
        twists = {x["id"] for x in outline["steps"] + (outline.get("go_deeper") or []) if "twist" in x}
        return [c for c in (practice or {}).get("checkpoints") or [] if not twists & set(c["steps"])]


def chapter(story, steps, b, topics):
    """{format: {"parts": [{part, title, html}]}}, as lld_chapter.build gives it. steps: the story's sections as story.build's
    chapter has them, each with the map beside it and its own heading, which a part leaves to the reader."""
    by_format = {t["format"]: t for t in topics}
    out = {}
    for fmt in b["formats"]:
        parts = [{"part": "checks", "title": by_format[fmt]["title"], "html": lld_chapter._checks(by_format[fmt])}]
        for section, step in zip(story["sections"], steps):
            html = step["html"].split("</h2>", 1)[1]
            if html and fmt in section.get("formats", [fmt]):   # Go deeper is only a heading
                parts.append({"part": section["id"], "title": section["title"], "html": html})
        out[fmt] = {"parts": parts}
    return out


def dossier(outline, story, blueprint, figures):
    """The dossier the Build rooms read (catalog/schema/build-dossier.schema.json says what each part is for), or None for a
    story without its lesson and interview. Its lesson keeps the writer's steps: frame, question, answers, beats, exit."""
    if "lesson" not in story or "interview" not in story:
        return None
    iv, lesson = story["interview"], story["lesson"]
    classes = next(x for x in figures if x["id"] == qf.CLASSES)
    sections = {s["id"]: s for s in story["sections"] if s["kind"] == "step"}
    titles = {i: s["title"].split(": ", 1)[1] for i, s in sections.items()}
    terms = [{k: v for k, v in (("name", t["name"]), ("plain", t["plain"]), ("step", t["step"]), ("also", t.get("also")),
                                ("heldBack", t.get("held_back")), ("sayInstead", t.get("say_instead"))) if v is not None} for t in story["terms"]]
    by_id = {t["id"]: made for t, made in zip(story["terms"], terms)}

    def figure(ref):
        """A picture as the board's menu names it. The class diagram goes up as its map, and the final map is the map whole."""
        fid, _, at = ref.partition("@")
        if fid not in (st.MAP, qf.CLASSES):
            return f"{fid}:{at}" if at else fid
        if not at or at == st.FINAL:
            return WHOLE_MAP
        group = st.map_stage(classes, outline, at)
        return f"{WHOLE_MAP}:{group}" if group else None

    def shown(x, key="shows"):
        name = figure(x[key]) if key in x else None
        return {"figures": [name]} if name else {}

    def beat(x):
        board = figure(x["board"]) if "board" in x else None
        return {"say": x["say"], **({"board": board} if board else {}), **({"note": x["note"]} if "note" in x else {})}

    # The stage of build.yaml each step teaches, so the room's spec opens no stage ahead of its step.
    taken = {s["id"]: s["stage"] for s in outline["steps"] if s.get("stage")}
    steps = []
    for s in lesson["steps"]:
        at = figure(f"{st.MAP}@{s['step']}")
        beats = [beat(x) for x in s["beats"]]
        wrong = [{"says": w["says"], "breaks": w["breaks"], **({"shows": name} if (name := shown(w).get("figures", [None])[0]) else {})}
                 for w in s["answers"].get("wrong") or []]
        # The step's own pictures, its part of the map last: the one the board lights.
        named = [x.get("board") for x in beats] + [x.get("shows") for x in wrong]
        named = list(dict.fromkeys(n for n in named if n and n.split(":")[0] != WHOLE_MAP)) + ([at] if at else [])
        exit_ = sections[s["step"]]["exit"]
        steps.append({"ask": s["ask"], "goal": f"They can answer: {exit_}", **({"figures": named} if named else {}), "story": {
            "id": s["step"], "title": titles[s["step"]], "frame": s["frame"], "right": s["answers"]["right"], "wrong": wrong, "hint": s["hint"],
            "beats": beats, "exit": exit_, **({"term": by_id[s["term"]]} if s.get("term") else {}), **({"map": at} if at else {}),
            **({"stage": taken[s["step"]]} if s["step"] in taken else {})}})

    def probe(p):
        return {"question": p["first"], "goodAnswer": p["good"], **{k: p[k] for k in ("stage", "twist") if k in p},
                **({"push": " Then: ".join(p["push"])} if p.get("push") else {})}

    held = [t for t in terms if t.get("heldBack")]
    levels = [("Mid", "mid"), ("Senior", "senior"), ("Staff", "staff")]
    path = [f"- {p['phase']}, about {p['minutes']} min" + (": " + "; ".join(titles[s] for s in p["steps"]) if p["steps"] else "") for p in iv["path"]]
    notes = [iv["notes"], f"Open with: {iv['opening']}", NO_ANSWERS, "The path, in order:\n" + "\n".join(path),
             "What each level reaches:\n" + "\n".join(f"- {name}: {iv['levels'][k]}" for name, k in levels)]
    return {
        "schema": 1,
        "clarifications": [{"question": c["ask"], "answer": c["answer"], "volunteer": False, **shown(c)} for c in iv["clarifications"]],
        "entities": iv["entities"],
        "approaches": [{"id": s["step"], "name": titles[s["step"]], "idea": sections[s["step"]]["idea"], "keyInsight": "; ".join(s["answers"]["right"]),
                        **({"strong": True} if s is lesson["steps"][-1] else {})} for s in lesson["steps"]],
        "wrongApproaches": [{"id": f"wrong-{i}", "idea": w["says"], "whyWrong": w["exposes"], "counterexample": w["case"], "probe": w["ask"], **shown(w)}
                            for i, w in enumerate(iv["wrong_roads"], 1)],
        "hints": [{"level": i, "text": text, "when": c["case"]}
                  for c in blueprint.ladder(outline, story.get("practice")) for i, text in enumerate(c["hints"], 1)],
        "deepDives": [probe(p) for p in iv["probes"] if "twist" not in p],
        "followUps": [probe(p) for p in iv["probes"] if "twist" in p],
        "rubric": [{"dimension": r["dimension"], "weak": r["weak"],
                    "strong": " ".join([r["strong"]] + [f"{name}: {r['level'][k]}" for name, k in levels if k in r.get("level", {})])} for r in iv["rubric"]],
        "neverReveal": [t["name"] for t in held],
        "safeWords": [{"for": t["name"], "say": t["sayInstead"]} for t in held],
        "interviewerNotes": "\n\n".join(notes),
        "teaching": {"intuition": "", "prerequisites": [], "lesson": steps, "recap": [beat(x) for x in lesson["recap"]], "terms": terms},
    }
