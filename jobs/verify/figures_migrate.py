"""Moves a question's older figures into a figures.yaml in figure format 1, once (question-figures.json retrofit).

    python jobs/verify/figures_migrate.py <question folder>... [--write]

Without --write it prints the figures.yaml it would write and what is left to do by hand. With --write it writes the file, takes
highLevel and figures out of solution.yaml (or figures out of build.yaml), and renames the chapter's data-system and data-flow
figures to data-figure. What it writes is a first draft and does not pass the check yet: every group is an answer, a title is
the old caption, and the numbers the older figures typed are listed for binding. A writer does the rest (docs/writing-solutions.md).
This script goes once the last question has moved.
"""
import re
import sys
from pathlib import Path

import yaml

sys.path.insert(0, str(Path(__file__).resolve().parent))
import figure_convert as fc  # noqa: E402
import figure_format as ff  # noqa: E402
import question_figures as qf  # noqa: E402

DROP = ("format", "made", "numbers")
HEAD = "# The figures of this question, in figure format 1 (formats/question-figures.schema.json).\n"


def draft(folder):
    """(the figures.yaml text, the lines a writer still has to act on)."""
    folder = Path(folder)
    if qf.written(folder):
        raise SystemExit(f"{folder.name}: figures.yaml is already written in figure format 1")
    sources = fc._sources(folder)
    ids = [fid for fid, _ in sources]
    if len(set(ids)) != len(ids):
        raise SystemExit(f"{folder.name}: two older figures share an id; rename one first")
    todo, out = [], []
    for fig in fc.question_figures(folder):
        typed = sorted({n for _, text in ff.ink({k: v for k, v in fig.items() if k != "data"}) for n in ff.typed_numbers(text)})
        fig = {k: v for k, v in fig.items() if k not in DROP}
        if "title" not in fig:
            fig = {"id": fig["id"], "form": fig["form"], "title": fig.get("caption", fig["id"].replace("-", " ")), **{k: v for k, v in fig.items() if k not in ("id", "form")}}
            if fig.get("caption") == fig["title"]:
                fig.pop("caption")
        groups = fig.get("reveal") or [{"id": "whole"}]
        fig["reveal"] = [{**g, "role": g.get("role", "answer")} for g in groups]
        if len(fig["title"]) > 60:
            todo.append(f"{fig['id']}: the title is {len(fig['title'])} characters, at most 60")
        if typed:
            todo.append(f"{fig['id']}: bind the numbers it types: {', '.join(typed)}")
        todo.append(f"{fig['id']}: split its groups by role, and check its title says no result")
        out.append(fig)
    text = HEAD + yaml.safe_dump({"format": 1, "figures": out}, sort_keys=False, allow_unicode=True, width=140, default_flow_style=None)
    return text, todo


def _cut(text, keys):
    """The YAML text with the named top-level blocks taken out, comments and order kept."""
    lines, out, skipping = text.splitlines(keepends=True), [], False
    for line in lines:
        top = re.match(r"^([A-Za-z_][A-Za-z0-9_]*):", line)
        if top:
            skipping = top.group(1) in keys
        if not skipping:
            out.append(line)
    return "".join(out)


def write(folder):
    folder = Path(folder)
    text, todo = draft(folder)
    (folder / qf.FILE).write_text(text, encoding="utf-8")
    for name, keys in (("solution.yaml", ("highLevel", "figures")), ("build.yaml", ("figures",))):
        path = folder / name
        if path.exists():
            path.write_text(_cut(path.read_text(encoding="utf-8"), keys), encoding="utf-8")
    chapter = folder / "chapter.html"
    if chapter.exists():
        html = chapter.read_text(encoding="utf-8")
        html = html.replace("<figure data-system>", '<figure data-figure="diagram">').replace("{{fig:system}}", "{{fig:diagram}}")
        html = re.sub(r'<figure data-flow="([a-z0-9-]+)">', r'<figure data-figure="\1">', html)
        html = re.sub(r"\{\{fig:flow-([a-z0-9-]+)\}\}", r"{{fig:\1}}", html)
        chapter.write_text(html, encoding="utf-8")
    return todo


def main(argv):
    folders = [a for a in argv if not a.startswith("--")]
    for folder in folders:
        if "--write" in argv:
            todo = write(folder)
            print(f"{Path(folder).name}: wrote figures.yaml")
        else:
            text, todo = draft(folder)
            print(text)
        for line in todo:
            print(f"  to do: {line}")


if __name__ == "__main__":
    main(sys.argv[1:])
