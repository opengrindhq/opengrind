import bisect


class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.values = sorted(nums)  # smallest first

    def add(self, val):
        at = bisect.bisect_right(self.values, val)
        self.values.insert(at, val)
        return self.values[-self.k]
