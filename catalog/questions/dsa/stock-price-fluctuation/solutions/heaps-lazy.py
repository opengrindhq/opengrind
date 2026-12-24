import heapq


class StockPrice:
    def __init__(self):
        self.prices = {}   # timestamp -> price, the only up-to-date record
        self.latest = 0    # the largest timestamp recorded so far
        self.high = []     # a max-heap of (price, timestamp); entries may be outdated
        self.low = []      # a min-heap of (price, timestamp); entries may be outdated

    def update(self, timestamp, price):
        self.prices[timestamp] = price
        self.latest = max(self.latest, timestamp)
        heapq.heappush_max(self.high, (price, timestamp))
        heapq.heappush(self.low, (price, timestamp))

    def current(self):
        return self.prices[self.latest]

    def maximum(self):
        # An entry is valid only while its timestamp still holds that price.
        while self.prices[self.high[0][1]] != self.high[0][0]:
            heapq.heappop_max(self.high)
        return self.high[0][0]

    def minimum(self):
        while self.prices[self.low[0][1]] != self.low[0][0]:
            heapq.heappop(self.low)
        return self.low[0][0]
