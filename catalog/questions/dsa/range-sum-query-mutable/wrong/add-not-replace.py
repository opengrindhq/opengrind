class NumArray:
    # Wrong on purpose: an update adds the new value to the tree instead of the change.
    def __init__(self, nums):
        self.n = len(nums)
        self.nums = list(nums)
        self.tree = [0] * (self.n + 1)
        for i, x in enumerate(nums):
            self._add(i + 1, x)

    def _add(self, i, delta):
        while i <= self.n:
            self.tree[i] += delta
            i += i & -i

    def _prefix(self, i):
        total = 0
        while i > 0:
            total += self.tree[i]
            i -= i & -i
        return total

    def update(self, index, val):
        self._add(index + 1, val)
        self.nums[index] = val

    def sum_range(self, left, right):
        return self._prefix(right + 1) - self._prefix(left)
