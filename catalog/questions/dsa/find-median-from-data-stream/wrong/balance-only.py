import heapq


class MedianFinder:
    def __init__(self):
        self.low = []   # max-heap, stored negated
        self.high = []  # min-heap

    def add_num(self, num):
        # Wrong on purpose: every number joins the smaller half, and the halves are only rebalanced by size.
        heapq.heappush(self.low, -num)
        if len(self.low) > len(self.high) + 1:
            heapq.heappush(self.high, -heapq.heappop(self.low))

    def find_median(self):
        if len(self.low) > len(self.high):
            return float(-self.low[0])
        return (-self.low[0] + self.high[0]) / 2
