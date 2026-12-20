import heapq


class MedianFinder:
    def __init__(self):
        self.low = []   # the lower half, a max-heap: low[0] is its largest
        self.high = []  # the upper half, a min-heap: high[0] is its smallest

    def add_num(self, num):
        # Every number goes into the lower half, and the lower half's largest crosses to the upper half.
        heapq.heappush_max(self.low, num)
        moved = heapq.heappop_max(self.low)
        heapq.heappush(self.high, moved)
        # The lower half keeps the extra number when the count is odd.
        if len(self.high) > len(self.low):
            back = heapq.heappop(self.high)
            heapq.heappush_max(self.low, back)

    def find_median(self):
        if len(self.low) > len(self.high):
            return float(self.low[0])
        return (self.low[0] + self.high[0]) / 2
