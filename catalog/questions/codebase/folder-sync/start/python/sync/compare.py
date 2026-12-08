"""Compares the source's snapshot with the target's, file by file.

Every file lands in one of four lists:

- same: at the same path on both sides, with the same content; nothing to do;
- changed: at the same path on both sides, with different content; the source's copy goes over;
- new: only in the source;
- gone: only in the target.

New and gone files are what renames are made from (renames.py). Paths are matched by their
folded form, so a file whose path differs only in case is at the same path on both sides.
"""
from collections import namedtuple

Diff = namedtuple("Diff", "same changed new gone")


def compare(source, target, reader):
    same, changed, new = [], [], []
    for key, mine in source.files.items():
        theirs = target.files.get(key)
        if theirs is None:
            new.append(mine)
        elif differs(mine, theirs, reader):
            changed.append(mine)
        else:
            same.append(mine)
    gone = [theirs for key, theirs in target.files.items() if key not in source.files]
    return Diff(same, changed, new, gone)


def differs(mine, theirs, reader):
    """Whether the source's file must be copied over the target's file at the same path."""
    if mine.size != theirs.size:
        return True
    if mine.mtime == theirs.mtime:
        return False
    return not reader.same_content(mine, theirs)
