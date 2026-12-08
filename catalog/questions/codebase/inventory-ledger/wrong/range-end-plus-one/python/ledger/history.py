"""Cost of goods: what left the shelves, and what came back, day by day."""
from bisect import bisect_left, bisect_right


class CostHistory:
    """One item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus for goods back.

    totals[i] is the sum of the first i + 1 amounts, so any run of days costs two lookups.
    """

    def __init__(self):
        self.days = []
        self.totals = []

    def record(self, day, amount):
        self.days.append(day)
        self.totals.append((self.totals[-1] if self.totals else 0) + amount)

    def drop_last(self):
        """Forgets the latest amount, when the move that recorded it is undone."""
        self.days.pop()
        self.totals.pop()

    def between(self, start, end):
        """The cost of goods from day start to day end, both days included."""
        if start > end:
            return 0
        first = bisect_left(self.days, start)
        last = min(bisect_left(self.days, end) + 1, len(self.days))
        return self._before(last) - self._before(first)

    def _before(self, i):
        return self.totals[i - 1] if i else 0
