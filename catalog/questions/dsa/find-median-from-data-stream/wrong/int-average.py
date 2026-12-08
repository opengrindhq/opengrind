import heapq


class MedianFinder:
    def __init__(self):
        self.low = []   # max-heap for the smaller half, stored negated
        self.high = []  # min-heap for the larger half

    def add_num(self, num):
        heapq.heappush(self.low, -num)
        heapq.heappush(self.high, -heapq.heappop(self.low))
        if len(self.high) > len(self.low):
            heapq.heappush(self.low, -heapq.heappop(self.high))

    def find_median(self):
        if len(self.low) > len(self.high):
            return float(-self.low[0])
        # Wrong on purpose: integer division drops the fraction of the average.
        return (-self.low[0] + self.high[0]) // 2
