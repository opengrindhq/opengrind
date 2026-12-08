import heapq


class MedianFinder:
    def __init__(self):
        self.low = []   # max-heap for the smaller half, stored negated
        self.high = []  # min-heap for the larger half

    def add_num(self, num):
        # Route every number through the smaller half, so its largest reaches the larger half.
        heapq.heappush(self.low, -num)
        heapq.heappush(self.high, -heapq.heappop(self.low))
        if len(self.high) > len(self.low):
            heapq.heappush(self.low, -heapq.heappop(self.high))

    def find_median(self):
        if len(self.low) > len(self.high):
            return float(-self.low[0])
        return (-self.low[0] + self.high[0]) / 2
