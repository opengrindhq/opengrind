import bisect


class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.values = sorted(nums)  # ascending

    def add(self, val):
        bisect.insort(self.values, val)
        return self.values[-self.k]
