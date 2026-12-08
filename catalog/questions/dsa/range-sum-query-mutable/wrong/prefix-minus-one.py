class NumArray:
    # Wrong on purpose: left = 0 reads the last running total through Python's negative index.
    def __init__(self, nums):
        self.nums = list(nums)
        self._rebuild()

    def _rebuild(self):
        self.totals = []
        running = 0
        for x in self.nums:
            running += x
            self.totals.append(running)

    def update(self, index, val):
        self.nums[index] = val
        self._rebuild()

    def sum_range(self, left, right):
        return self.totals[right] - self.totals[left - 1]
