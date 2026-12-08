"""FolderSync: works out how to bring the backup in step with the working folder.

The scanners on the two disks write a snapshot each; load them, then ask for the plan:

    tool = FolderSync()
    tool.load_source(open("work.snapshot").read())
    tool.load_target(open("backup.snapshot").read())
    tool.plan()                 # ['mkdir photos/2025', 'copy notes/todo.txt', ...]
    tool.fingerprints_read()    # how many files the plan had to read

The tool only plans. The copier carries the lines out, and the scanners send fresh snapshots
afterwards, so a snapshot may be loaded again at any time and the next plan uses it.
"""
from sync.compare import compare
from sync.fingerprints import FingerprintReader
from sync.plan import count_kinds, plan_lines
from sync.renames import find_renames
from sync.snapshot import Snapshot, parse_snapshot


class FolderSync:
    def __init__(self):
        self.source = Snapshot()
        self.target = Snapshot()
        self.reader = FingerprintReader()
        self.reads = 0

    def load_source(self, text):
        """Takes the whole text of the working folder's snapshot, in place of the last one."""
        self.source = parse_snapshot(text)

    def load_target(self, text):
        """Takes the whole text of the backup's snapshot, in place of the last one."""
        self.target = parse_snapshot(text)

    def plan(self):
        reader = self.reader = FingerprintReader()
        reader.start_plan()
        diff = compare(self.source, self.target, reader)
        renames = find_renames(diff.new, diff.gone, reader)
        self.reads = reader.reads
        return plan_lines(self.source, self.target, diff, renames)

    def fingerprints_read(self):
        """How many fingerprints the last plan read; 0 before any plan."""
        return self.reads

    def summary(self):
        """One line for the copier's log, such as '3 copy, 1 delete; 12 files read'."""
        counts = count_kinds(self.plan())
        kinds = ", ".join(f"{counts[k]} {k}" for k in ("mkdir", "rename", "copy", "delete", "rmdir") if k in counts)
        return f"{kinds or 'nothing to do'}; {self.reads} files read"
