class StockPrice:
    def __init__(self):
        self.prices = {}  # timestamp -> price

    def update(self, timestamp, price):
        self.prices[timestamp] = price

    def current(self):
        latest = max(self.prices)
        return self.prices[latest]

    def maximum(self):
        return max(self.prices.values())

    def minimum(self):
        return min(self.prices.values())
