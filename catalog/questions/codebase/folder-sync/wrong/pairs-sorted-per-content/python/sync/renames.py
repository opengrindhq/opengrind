"""Finds the files that moved.

A file that left one path in the target and turned up at another in the source, with the same
content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
copying it again means sending every byte, so the plan renames such files instead.
"""
from collections import deque, namedtuple

from sync.fingerprints import SOURCE, TARGET
from sync.paths import parent

# A target file `old` that becomes the source file `new`.
Rename = namedtuple("Rename", "old new")


def find_renames(new, gone, reader):
    """The renames that turn gone target files into new source files.

    Each file is in one rename at most. Pairs whose files are in the same folder are taken first,
    then the rest, each in order of the new path and then the old path, skipping a pair once
    either of its files is taken. Empty files are left out: they cost nothing to copy, and every
    empty file looks like every other.

    Only a size found on both sides can make a rename, so only files of such a size are read.
    Files are grouped by content, and within a group the rule above comes down to matching the
    sorted lists in turn: first folder by folder, then whatever is left.
    """
    new = [entry for entry in new if entry.size]
    gone = [old for old in gone if old.size]
    shared = {entry.size for entry in new} & {old.size for old in gone}

    groups = {}  # (size, fingerprint) -> (gone files, new files)
    for old in gone:
        if old.size in shared:
            groups.setdefault((old.size, reader.read(TARGET, old)), ([], []))[0].append(old)
    for entry in new:
        if entry.size in shared:
            group = groups.get((entry.size, reader.read(SOURCE, entry)))
            if group is not None:
                group[1].append(entry)

    renames = []
    for olds, news in groups.values():
        if news:
            renames.extend(match_group(olds, news))
    return renames


def match_group(olds, news):
    """Pairs files that all hold the same content, by the rule in find_renames."""
    ranked = []
    for entry in news:
        for old in olds:
            ranked.append(((parent(old.key) != parent(entry.key), entry.key, old.key), old, entry))
    ranked.sort(key=lambda pair: pair[0])
    pairs, taken_old, taken_new = [], set(), set()
    for _, old, entry in ranked:
        if old.key in taken_old or entry.key in taken_new:
            continue
        taken_old.add(old.key)
        taken_new.add(entry.key)
        pairs.append(Rename(old, entry))
    return pairs
