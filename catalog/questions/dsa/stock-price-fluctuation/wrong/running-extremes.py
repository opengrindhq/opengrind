class StockPrice:
    # Wrong on purpose: the highest and lowest are updated only when a new price beats them, so a
    # correction never lowers the highest or raises the lowest.
    def __init__(self):
        self.prices = {}
        self.latest = 0
        self.high = None
        self.low = None

    def update(self, timestamp, price):
        self.prices[timestamp] = price
        self.latest = max(self.latest, timestamp)
        self.high = price if self.high is None else max(self.high, price)
        self.low = price if self.low is None else min(self.low, price)

    def current(self):
        return self.prices[self.latest]

    def maximum(self):
        return self.high

    def minimum(self):
        return self.low
