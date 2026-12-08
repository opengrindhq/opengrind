"""Reading the calendar exports people upload: one busy time to a line."""
import re

from .clock import parse_time

_DATE = re.compile(r"\d{4}-\d{2}-\d{2}")


def read_export(text):
    """The busy times in an export, as (start, end) pairs of minutes, in the order of the lines.

    A line is a start, the word 'to', an end, and then an optional title:

        2026-03-02 10:00 to 2026-03-02 11:00 Design review
        2026-03-02 14:00 to 15:30 Interviews

    An end written without a date is on the start's date. Blank lines, and lines whose first character other than a space is '#', are skipped.
    """
    out = []
    for number, line in enumerate(text.splitlines(), start=1):
        line = line.strip()
        if not line or line.startswith("#"):
            continue
        parts = line.split()
        if len(parts) < 4 or parts[2] != "to":
            raise ValueError(f"line {number} is not a busy time: {line!r}")
        start = parse_time(f"{parts[0]} {parts[1]}")
        if _DATE.fullmatch(parts[3]):
            if len(parts) < 5:
                raise ValueError(f"line {number} has no end time: {line!r}")
            end = parse_time(f"{parts[3]} {parts[4]}")
        else:
            end = parse_time(f"{parts[0]} {parts[3]}")
        out.append((start, end))
    return out
