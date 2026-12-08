"""Finds the files that moved.

A file that left one path in the target and turned up at another in the source, with the same
content, was moved or renamed. Renaming it on the backup disk is instant, while deleting it and
copying it again means sending every byte, so the plan renames such files instead.
"""
from collections import namedtuple

from sync.fingerprints import SOURCE, TARGET
from sync.paths import name, parent

# A target file `old` that becomes the source file `new`.
Rename = namedtuple("Rename", "old new")


def find_renames(new, gone, reader):
    """The renames that turn gone target files into new source files.

    Each file is in one rename at most. When files could pair up in more than one way, every
    possible pair is ranked and the pairs are taken best first, skipping a pair once either of its
    files is taken. Empty files are left out: they cost nothing to copy, and every empty file
    looks like every other.
    """
    by_content = {}
    for old in gone:
        if old.size:
            by_content.setdefault((old.size, reader.read(TARGET, old)), []).append(old)

    pairs = []
    for entry in new:
        if not entry.size:
            continue
        for old in by_content.get((entry.size, reader.read(SOURCE, entry)), []):
            rank = (parent(old.key) != parent(entry.key), name(old.key) != name(entry.key), entry.key, old.key)
            pairs.append((rank, old, entry))
    pairs.sort(key=lambda pair: pair[0])

    renames = []
    taken_old, taken_new = set(), set()
    for _, old, entry in pairs:
        if old.key in taken_old or entry.key in taken_new:
            continue
        taken_old.add(old.key)
        taken_new.add(entry.key)
        renames.append(Rename(old, entry))
    return renames
