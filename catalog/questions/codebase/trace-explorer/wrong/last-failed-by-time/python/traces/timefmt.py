"""Clock times as the logs write them, such as 09:30:01.250, and durations for people to read.

Times are kept as whole milliseconds since midnight. Every service writes its logs in the same
time zone, and a request never runs across midnight, so there is no date to carry.
"""

MS_PER_SECOND = 1000
MS_PER_MINUTE = 60 * MS_PER_SECOND
MS_PER_HOUR = 60 * MS_PER_MINUTE


def parse_time(text):
    """'09:30:01.250' as milliseconds since midnight. The part after the point may be left out."""
    clock, _, fraction = text.partition(".")
    parts = clock.split(":")
    if len(parts) != 3:
        raise ValueError(f"not a time: {text!r}")
    hours, minutes, seconds = (int(p) for p in parts)
    if not (0 <= hours < 24 and 0 <= minutes < 60 and 0 <= seconds < 60):
        raise ValueError(f"not a time: {text!r}")
    millis = int((fraction + "00")[:3]) if fraction else 0
    return hours * MS_PER_HOUR + minutes * MS_PER_MINUTE + seconds * MS_PER_SECOND + millis


def format_time(ms):
    """Milliseconds since midnight as 09:30:01.250."""
    hours, rest = divmod(ms, MS_PER_HOUR)
    minutes, rest = divmod(rest, MS_PER_MINUTE)
    seconds, millis = divmod(rest, MS_PER_SECOND)
    return f"{hours:02d}:{minutes:02d}:{seconds:02d}.{millis:03d}"


def format_duration(ms):
    """65 as '65ms', 1250 as '1.250s'."""
    if ms < MS_PER_SECOND:
        return f"{ms}ms"
    seconds, millis = divmod(ms, MS_PER_SECOND)
    return f"{seconds}.{millis:03d}s"
