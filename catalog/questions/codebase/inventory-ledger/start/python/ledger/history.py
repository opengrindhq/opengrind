"""Cost of goods: what left the shelves, and what came back, day by day."""
from bisect import bisect_left


class CostHistory:
    """One item's shipments and returns in day order, each with its cost in cents: plus for goods out, minus for goods back."""

    def __init__(self):
        self.days = []
        self.amounts = []

    def record(self, day, amount):
        self.days.append(day)
        self.amounts.append(amount)

    def between(self, start, end):
        """The cost of goods from day start to day end."""
        if start > end:
            return 0
        first = bisect_left(self.days, start)
        last = bisect_left(self.days, end)
        return sum(self.amounts[first:last])
