"""Saving the board as text and reading it back, for the nightly backup.

The first line names the format and holds how many submissions the log had numbered, so numbering
carries on after a restore. Then one line per player, best first: id, best score, and the number
of the submission that set it.
"""
from . import names
from .entry import Entry, is_valid_score

HEADER = "leaderboard-v1"


class SnapshotError(ValueError):
    pass


def write(entries, submissions):
    lines = [f"{HEADER} {submissions}"]
    lines.extend(f"{entry.name} {entry.score} {entry.reached}" for entry in entries)
    return "\n".join(lines) + "\n"


def read(text):
    """(entries, submissions) from a snapshot. Raises SnapshotError on anything it doesn't recognise."""
    lines = text.splitlines()
    head = lines[0].split() if lines else []
    if len(head) != 2 or head[0] != HEADER or not head[1].isdigit():
        raise SnapshotError("not a leaderboard snapshot")
    submissions = int(head[1])
    entries, seen = [], set()
    for number, line in enumerate(lines[1:], start=2):
        if not line.strip():
            continue
        parts = line.split()
        if len(parts) != 3:
            raise SnapshotError(f"line {number}: expected an id, a score and a number")
        name, score, reached = parts
        if not names.is_valid(name) or name in seen:
            raise SnapshotError(f"line {number}: bad or repeated id {name!r}")
        try:
            score, reached = int(score), int(reached)
        except ValueError:
            raise SnapshotError(f"line {number}: the score and number must be integers") from None
        if not is_valid_score(score) or not 0 < reached <= submissions:
            raise SnapshotError(f"line {number}: score or number out of range")
        seen.add(name)
        entries.append(Entry(name, score, reached))
    return entries, submissions
