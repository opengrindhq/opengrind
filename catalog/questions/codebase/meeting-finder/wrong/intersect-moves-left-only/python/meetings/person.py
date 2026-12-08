"""One person's calendar: their working hours and the times they're busy."""
from . import intervals
from .hours import Hours


class Person:
    def __init__(self, name):
        self.name = name
        self.hours = Hours()
        self.busy = []  # (start, end) pairs, in the order they were added

    def set_hours(self, start, end):
        """Replaces the working hours, for every day."""
        self.hours = Hours(start, end)

    def add_busy(self, start, end):
        """Marks [start, end) busy. A busy time that ends at or before it starts is ignored."""
        if start < end:
            self.busy.append((start, end))

    def free(self, lo, hi):
        """The times in [lo, hi) when this person is working and not busy, in time order."""
        busy = intervals.merge(self.busy)
        return intervals.subtract(self.hours.windows(lo, hi), busy)
