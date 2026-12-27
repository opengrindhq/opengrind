class RangeFreqQuery:
    def __init__(self, arr):
        self.positions = {}  # value -> its positions, in increasing order
        for i, v in enumerate(arr):
            self.positions.setdefault(v, []).append(i)

    def query(self, left, right, value):
        spots = self.positions.get(value, [])
        before = self.count_below(spots, left)      # positions before the range
        up_to = self.count_below(spots, right + 1)  # positions at most right
        return up_to - before

    # How many positions in spots are below limit.
    def count_below(self, spots, limit):
        lo, hi = 0, len(spots)
        while lo < hi:
            mid = (lo + hi) // 2
            spot = spots[mid]
            if spot < limit:
                lo = mid + 1  # spot and every position before it are below limit
            else:
                hi = mid  # spot and every position after it are at least limit
        return lo
