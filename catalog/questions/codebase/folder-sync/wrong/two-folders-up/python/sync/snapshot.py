"""A snapshot: what one folder holds, one line per file, written by the scanner on that disk.

    photos/2024/beach.jpg 2483921 1730000000 9f3a12bc
    photos/empty/

A file's line has four fields split by spaces: its path, its size in bytes, when it was last
modified (whole seconds since 1970) and a fingerprint of its content. A line that ends in '/' is
a folder. The scanner writes one only for a folder that holds nothing, since a folder that holds
something shows in the paths inside it. Blank lines are skipped.
"""
from dataclasses import dataclass

from sync.paths import fold, parent, problem


class SnapshotFormatError(ValueError):
    def __init__(self, number, line, why):
        super().__init__(f"line {number}: {why}: {line!r}")
        self.number = number


@dataclass(frozen=True)
class FileEntry:
    path: str  # as the snapshot spells it
    size: int  # bytes
    mtime: int  # seconds since 1970
    fingerprint: str  # look at it through a FingerprintReader, which counts what it reads

    @property
    def key(self):
        """What the file is found by: its folded path."""
        return fold(self.path)


class Snapshot:
    def __init__(self):
        self.files = {}  # folded path -> FileEntry
        self.folders = set()  # every folder the snapshot has, as spelled

    def add_file(self, entry):
        if entry.key in self.files:
            raise ValueError(f"{entry.path} is in the snapshot twice")
        self.files[entry.key] = entry
        self.add_folder(parent(entry.path))

    def add_folder(self, path):
        if path:
            self.folders.add(path)
            if parent(path):
                self.folders.add(parent(path))

    def total_size(self):
        return sum(entry.size for entry in self.files.values())

    def __len__(self):
        return len(self.files)


def parse_snapshot(text):
    """The snapshot written as text, one line per file or empty folder."""
    snapshot = Snapshot()
    for number, raw in enumerate(text.splitlines(), start=1):
        line = raw.strip()
        if not line:
            continue
        if line.endswith("/"):
            path = line[:-1]
            why = problem(path)
            if why:
                raise SnapshotFormatError(number, line, why)
            snapshot.add_folder(path)
            continue
        try:
            entry = parse_file_line(line)
            snapshot.add_file(entry)
        except ValueError as e:
            raise SnapshotFormatError(number, line, str(e)) from None
    return snapshot


def parse_file_line(line):
    fields = line.split()
    if len(fields) != 4:
        raise ValueError(f"expected 4 fields, found {len(fields)}")
    path, size, mtime, fingerprint = fields
    why = problem(path)
    if why:
        raise ValueError(why)
    if not (size.isdigit() and mtime.isdigit()):
        raise ValueError("size and time are whole numbers")
    return FileEntry(path, int(size), int(mtime), fingerprint)
