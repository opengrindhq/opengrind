import heapq


class MedianFinder:
    def __init__(self):
        self.low = []   # the lower half, a max-heap: low[0] is its largest
        self.high = []  # the upper half, a min-heap: high[0] is its smallest

    def add_num(self, num):
        # Wrong on purpose: every number joins the lower half, and the halves are only rebalanced by size.
        heapq.heappush_max(self.low, num)
        if len(self.low) > len(self.high) + 1:
            moved = heapq.heappop_max(self.low)
            heapq.heappush(self.high, moved)

    def find_median(self):
        if len(self.low) > len(self.high):
            return float(self.low[0])
        return (self.low[0] + self.high[0]) / 2
