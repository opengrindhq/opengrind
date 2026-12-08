"""Event times and days as the shop's pages send them: 2027-3-9 19:30 for a time, 2027-3-9 for a day.

Both are turned into minutes counted from the start of year 1, so they can be compared with each other.
"""
import datetime

MINUTES_PER_DAY = 24 * 60


class DateError(ValueError):
    """A time or a day that can't be read."""


def parse_day(text):
    """The first minute of the day that text such as 2027-3-31 names."""
    parts = text.strip().split("-")
    if len(parts) != 3 or not all(part.isdigit() for part in parts):
        raise DateError(f"not a day: {text!r}")
    year, month, day = (int(part) for part in parts)
    try:
        ordinal = datetime.date(year, month, day).toordinal()
    except ValueError:
        raise DateError(f"not a day: {text!r}") from None
    return (ordinal - 1) * MINUTES_PER_DAY


def parse_time(text):
    """The minute that text such as 2027-3-9 19:30 names, on the same count as parse_day."""
    pieces = text.strip().split()
    if len(pieces) != 2:
        raise DateError(f"not a time: {text!r}")
    day, clock = pieces
    hours, colon, minutes = clock.partition(":")
    if not colon or not hours.isdigit() or not minutes.isdigit() or len(hours) > 2 or len(minutes) != 2:
        raise DateError(f"not a time: {text!r}")
    hours, minutes = int(hours), int(minutes)
    if hours > 23 or minutes > 59:
        raise DateError(f"not a time: {text!r}")
    return parse_day(day) + hours * 60 + minutes
