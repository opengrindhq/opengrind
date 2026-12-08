"""The one clock the application reads. It tells the time in UTC, as a plain datetime: code that needs the clinic's
local date or time goes through clinic.util.clinic_time."""
from datetime import datetime, timezone

from clinic.config import clinic_settings


class Clock:
    def now(self) -> datetime:
        raise NotImplementedError


class SystemClock(Clock):
    def now(self) -> datetime:
        return datetime.now(timezone.utc).replace(tzinfo=None)


class FixedClock(Clock):
    """A clock that never moves, for demos and tests."""

    def __init__(self, instant: datetime):
        self.instant = instant

    def now(self) -> datetime:
        return self.instant


def parse_instant(text: str) -> datetime:
    """`2027-03-15T13:00:00Z` (or with an offset) as a plain UTC datetime."""
    if text.endswith("Z"):
        text = text[:-1] + "+00:00"
    parsed = datetime.fromisoformat(text)
    if parsed.tzinfo is not None:
        parsed = parsed.astimezone(timezone.utc).replace(tzinfo=None)
    return parsed


def get_clock() -> Clock:
    fixed = clinic_settings().clock_fixed_instant
    return FixedClock(parse_instant(fixed)) if fixed else SystemClock()
