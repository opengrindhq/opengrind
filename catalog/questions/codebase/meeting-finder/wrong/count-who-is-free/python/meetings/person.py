"""One person's calendar: their working hours and the times they're busy."""
from bisect import bisect_left, bisect_right

from . import intervals
from .hours import Hours


class Person:
    def __init__(self, name):
        self.name = name
        self.hours = Hours()
        # The busy times, merged and in time order: the k-th runs from starts[k] up to ends[k]. Merged, so both
        # lists are sorted and bisect can find the busy times near any minute.
        self.starts = []
        self.ends = []

    def set_hours(self, start, end):
        """Replaces the working hours, for every day."""
        self.hours = Hours(start, end)

    def add_busy(self, start, end):
        """Marks [start, end) busy. A busy time that ends at or before it starts is ignored."""
        if start >= end:
            return
        i = bisect_left(self.ends, start)    # the first busy time that ends at or after this one starts
        j = bisect_right(self.starts, end)   # one past the last that starts at or before this one ends
        if i < j:
            start = min(start, self.starts[i])
            end = max(end, self.ends[j - 1])
        self.starts[i:j] = [start]
        self.ends[i:j] = [end]

    def busy_between(self, lo, hi):
        """The busy times that overlap [lo, hi), in time order."""
        i = bisect_right(self.ends, lo)
        j = bisect_left(self.starts, hi)
        return list(zip(self.starts[i:j], self.ends[i:j]))

    def free(self, lo, hi):
        """The times in [lo, hi) when this person is working and not busy, in time order."""
        return intervals.subtract(self.hours.windows(lo, hi), self.busy_between(lo, hi))

    def next_free(self, t):
        """The first minute at or after t when this person is working and not busy."""
        while True:
            start, _ = self.hours.window_at(t)
            t = max(t, start)
            k = bisect_right(self.starts, t) - 1
            if k >= 0 and self.ends[k] > t:
                t = self.ends[k]
            else:
                return t

    def free_until(self, t):
        """For a minute t when this person is free: the first minute after it when they aren't."""
        _, end = self.hours.window_at(t)
        k = bisect_right(self.starts, t)
        return min(end, self.starts[k]) if k < len(self.starts) else end
