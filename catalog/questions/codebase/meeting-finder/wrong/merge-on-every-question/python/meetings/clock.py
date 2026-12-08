"""Times as the scheduler keeps them: whole minutes counted from 2000-01-01 00:00.

Everything is in the company's one time zone, which has no clock changes, so a day is always 1440 minutes.
"""
import re
from datetime import date

MINUTES_PER_DAY = 24 * 60

_EPOCH_DAY = date(2000, 1, 1).toordinal()
_TIME = re.compile(r"(\d{4})-(\d{2})-(\d{2}) (\d{2}):(\d{2})")
_HOUR = re.compile(r"(\d{2}):(\d{2})")


def parse_time(text):
    """'2026-03-02 09:30' as minutes since the epoch."""
    match = _TIME.fullmatch(text.strip())
    if match is None:
        raise ValueError(f"not a time: {text!r}")
    year, month, day, hour, minute = (int(part) for part in match.groups())
    if hour > 23 or minute > 59:
        raise ValueError(f"not a time: {text!r}")
    days = date(year, month, day).toordinal() - _EPOCH_DAY
    return days * MINUTES_PER_DAY + hour * 60 + minute


def format_time(minutes):
    """Minutes since the epoch as '2026-03-02 09:30'."""
    days, rest = divmod(minutes, MINUTES_PER_DAY)
    day = date.fromordinal(_EPOCH_DAY + days)
    hour, minute = divmod(rest, 60)
    return f"{day.year:04d}-{day.month:02d}-{day.day:02d} {hour:02d}:{minute:02d}"


def parse_hour(text):
    """'17:30' as minutes after midnight."""
    match = _HOUR.fullmatch(text.strip())
    if match is None:
        raise ValueError(f"not a time of day: {text!r}")
    hour, minute = int(match.group(1)), int(match.group(2))
    if hour > 23 or minute > 59:
        raise ValueError(f"not a time of day: {text!r}")
    return hour * 60 + minute


def format_slot(start, end):
    """A stretch of time as the API shows it: '2026-03-02 09:00 to 2026-03-02 10:30'."""
    return f"{format_time(start)} to {format_time(end)}"
