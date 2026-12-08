"""How the API writes dates and times. Appointment times are local and have no zone (`2027-03-16T10:30:00`);
timestamps of events are UTC instants (`2027-03-01T15:00:00Z`)."""
from datetime import date, datetime, time


def local_datetime(value: datetime | None) -> str | None:
    return None if value is None else value.isoformat(timespec="seconds")


def instant(value: datetime | None) -> str | None:
    if value is None:
        return None
    return value.isoformat(timespec="microseconds" if value.microsecond else "seconds") + "Z"


def day(value: date | None) -> str | None:
    return None if value is None else value.isoformat()


def clock_time(value: time) -> str:
    return value.strftime("%H:%M")
