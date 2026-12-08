class Sales:
    """The money taken and the cups sold."""

    def __init__(self):
        self.revenue = 0
        self.counts = {}

    def record(self, drink, price):
        self.revenue += price
        self.counts[drink] = self.count(drink) + 1

    def total(self):
        return self.revenue

    def count(self, drink):
        return self.counts.get(drink, 0)
