"""Fingerprints of file content, and what reading them costs.

A snapshot carries each file's fingerprint, but on a real disk working one out means reading the
whole file, which is what makes a sync slow. So the tool never takes a fingerprint straight from a
FileEntry: it asks a FingerprintReader, which counts each file it reads.
"""

SOURCE = "source"
TARGET = "target"


class FingerprintReader:
    """Reads fingerprints for one plan. A file looked at twice is read once."""

    def __init__(self):
        self.known = {}  # (side, folded path) -> fingerprint
        self.reads = 0

    def read(self, side, entry):
        key = (side, entry.key)
        if key not in self.known:
            self.known[key] = entry.fingerprint
            self.reads += 1
        return self.known[key]

    def same_content(self, mine, theirs):
        """Whether a source file and a target file hold the same bytes. Two empty files always do."""
        if mine.size != theirs.size:
            return False
        if mine.size == 0:
            return True
        return self.read(SOURCE, mine) == self.read(TARGET, theirs)
