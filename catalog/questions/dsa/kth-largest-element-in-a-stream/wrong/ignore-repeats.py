class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.values = set(nums)

    def add(self, val):
        self.values.add(val)
        return sorted(self.values, reverse=True)[self.k - 1]
