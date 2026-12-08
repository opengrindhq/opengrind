"""Turns a comparison into the plan's lines, in the order the copier carries them out.

    mkdir photos/2025
    rename photos/img_0412.jpg photos/2025/beach.jpg
    copy notes/todo.txt
    delete drafts/old.txt
    rmdir drafts

Folders are made before anything is put in them, and removed after everything has left them.
Within each kind, lines are in order of their folded path; renames by their new path.
"""
from sync.paths import fold


def plan_lines(source, target, diff, renames):
    made, removed = folder_changes(source, target)
    renamed_old = {r.old.key for r in renames}
    renamed_new = {r.new.key for r in renames}

    copies = diff.changed + [entry for entry in diff.new if entry.key not in renamed_new]
    deletes = [entry for entry in diff.gone if entry.key not in renamed_old]

    lines = [f"mkdir {path}" for path in made]
    lines += [f"rename {r.old.path} {r.new.path}" for r in sorted(renames, key=lambda r: r.new.key)]
    lines += [f"copy {entry.path}" for entry in sorted(copies, key=lambda e: e.key)]
    lines += [f"delete {entry.path}" for entry in sorted(deletes, key=lambda e: e.key)]
    lines += [f"rmdir {path}" for path in removed]
    return lines


def folder_changes(source, target):
    """The folders to make, outermost first, and the folders to remove, innermost first."""
    mine = {fold(path) for path in source.folders}
    theirs = {fold(path) for path in target.folders}
    made = sorted((path for path in source.folders if fold(path) not in theirs), key=fold)
    removed = sorted((path for path in target.folders if fold(path) not in mine), key=fold, reverse=True)
    return made, removed


def count_kinds(lines):
    """How many lines of each kind a plan has, for the summary the copier logs."""
    counts = {}
    for line in lines:
        kind = line.split(" ", 1)[0]
        counts[kind] = counts.get(kind, 0) + 1
    return counts
