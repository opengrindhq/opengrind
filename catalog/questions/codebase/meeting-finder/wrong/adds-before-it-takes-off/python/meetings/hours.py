"""Working hours: the same hours every day of the week, weekends included."""
from .clock import MINUTES_PER_DAY, parse_hour

DEFAULT_START = "09:00"
DEFAULT_END = "17:00"


class Hours:
    """When someone works each day. If the end is earlier than the start, the hours run past midnight:
    22:00 to 06:00 is a night shift that starts each evening and ends the next morning."""

    def __init__(self, start=DEFAULT_START, end=DEFAULT_END):
        self.start = parse_hour(start)
        self.end = parse_hour(end)
        if self.start == self.end:
            raise ValueError("working hours must start and end at different times")

    def length(self):
        """How many minutes one day's hours last."""
        return (self.end - self.start) % MINUTES_PER_DAY

    def windows(self, lo, hi):
        """The working windows that overlap [lo, hi), in time order, cut to fit inside it."""
        out = []
        first_day = lo // MINUTES_PER_DAY - 1
        last_day = (hi - 1) // MINUTES_PER_DAY
        for day in range(first_day, last_day + 1):
            start = day * MINUTES_PER_DAY + self.start
            end = start + self.length()
            start, end = max(start, lo), min(end, hi)
            if start < end:
                out.append((start, end))
        return out

    def window_at(self, t):
        """The working window that holds minute t, or else the next one to start, as a (start, end) pair."""
        day = t // MINUTES_PER_DAY
        for d in (day - 1, day, day + 1):
            start = d * MINUTES_PER_DAY + self.start
            end = start + self.length()
            if end > t:
                return start, end
