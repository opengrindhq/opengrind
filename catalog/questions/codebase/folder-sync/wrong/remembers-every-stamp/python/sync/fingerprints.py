"""Fingerprints of file content, and what reading them costs.

A snapshot carries each file's fingerprint, but on a real disk working one out means reading the
whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight from a
FileEntry: it asks a FingerprintReader, which counts each file it reads.
"""

SOURCE = "source"
TARGET = "target"


def stamp(entry):
    """What tells a file that changed from one that didn't."""
    return (entry.size, entry.mtime, entry.fingerprint)


class FingerprintReader:
    """Reads fingerprints for every plan of one tool, and remembers them.

    A file is read again only when its line in a newer snapshot has a new size, time or
    fingerprint; a file looked at twice in one plan is read once.
    """

    def __init__(self):
        self.known = {}  # (side, folded path) -> (stamp, fingerprint)
        self.reads = 0

    def start_plan(self):
        self.reads = 0

    def read(self, side, entry):
        key = (side, entry.key, stamp(entry))
        seen = self.known.get(key)
        if seen is not None and seen[0] == stamp(entry):
            return seen[1]
        self.known[key] = (stamp(entry), entry.fingerprint)
        self.reads += 1
        return entry.fingerprint

    def same_content(self, mine, theirs):
        """Whether a source file and a target file hold the same bytes. Two empty files always do."""
        if mine.size != theirs.size:
            return False
        if mine.size == 0:
            return True
        return self.read(SOURCE, mine) == self.read(TARGET, theirs)
