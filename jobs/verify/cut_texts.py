#!/usr/bin/env python3
"""A text without quotes ends at " #": YAML reads the rest of the line as a comment, and the reader gets half a sentence.

  cut_texts.py [ids…]   those questions' YAML files, or every question's. Exit 1 when a text is cut.

A comment after a value keeps two spaces before its #, which is how this tells the two apart.
"""
import re
import sys
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[2]
LOADER = getattr(yaml, "CSafeLoader", yaml.SafeLoader)


def cut(text):
    """(line number, the text as YAML reads it, what it drops) for each cut text."""
    if " #" not in text:
        return []
    lines, found, todo = text.split("\n"), [], [yaml.compose(text, Loader=LOADER)]
    while todo:
        node = todo.pop()
        if isinstance(node, yaml.MappingNode):
            todo += [part for pair in node.value for part in pair]
        elif isinstance(node, yaml.SequenceNode):
            todo += node.value
        elif node is not None and not node.style and " " in node.value:   # "" from libyaml, None from the Python loader
            end = node.end_mark
            rest = lines[end.line][end.column:] if end.line < len(lines) else ""
            if re.match(r" #", rest):
                found.append((end.line + 1, node.value, rest.strip()))
    return sorted(found)


def main(ids):
    bad = 0
    for path in sorted((ROOT / "catalog/questions").rglob("*.yaml")):
        if ids and not ids & set(path.parts):
            continue
        for line, kept, lost in cut(path.read_text()):
            bad += 1
            print(f"{path.relative_to(ROOT)}:{line}: the text stops at \"{kept[-40:]}\" and drops \"{lost[:60]}\". Put quotes around it "
                  "(or two spaces before a real comment's #)")
    print(f"cut texts: {bad} cut" if bad else "cut texts: none")
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main(set(sys.argv[1:])))
