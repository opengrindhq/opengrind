"""Text views of the board for the support console. The game never reads these."""
from . import names


def table(entries, first_place=1):
    """One line per entry, lined up in columns: place, id, score."""
    lines = []
    for offset, entry in enumerate(entries):
        place = first_place + offset
        lines.append(f"{place:>7}. {names.shorten(entry.name):<12} {entry.score:>11}")
    return "\n".join(lines)


def history(player, submissions):
    """A player's latest submissions, newest first, each marked kept or not."""
    if not submissions:
        return f"{player}: no submissions"
    lines = [f"{player}:"]
    lines.extend("  " + submission.describe() for submission in submissions)
    return "\n".join(lines)
