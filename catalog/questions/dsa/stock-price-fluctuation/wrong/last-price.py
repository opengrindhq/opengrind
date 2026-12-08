class StockPrice:
    # Wrong on purpose: the current price is the price from the most recent update call.
    def __init__(self):
        self.prices = {}
        self.last = 0

    def update(self, timestamp, price):
        self.prices[timestamp] = price
        self.last = price

    def current(self):
        return self.last

    def maximum(self):
        return max(self.prices.values())

    def minimum(self):
        return min(self.prices.values())
