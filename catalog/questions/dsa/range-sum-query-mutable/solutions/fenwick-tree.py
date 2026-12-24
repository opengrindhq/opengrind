class NumArray:
    def __init__(self, nums: list[int]):
        self.n = len(nums)
        self.nums = list(nums)
        self.tree = [0] * (self.n + 1)
        for i, x in enumerate(nums):
            self._add(i + 1, x)

    def _add(self, i: int, delta: int) -> None:
        while i <= self.n:
            self.tree[i] += delta
            i += i & -i

    def _prefix(self, i: int) -> int:
        total = 0
        while i > 0:
            total += self.tree[i]
            i -= i & -i
        return total

    def update(self, index: int, val: int) -> None:
        change = val - self.nums[index]
        self._add(index + 1, change)
        self.nums[index] = val

    def sum_range(self, left: int, right: int) -> int:
        up_to_right = self._prefix(right + 1)
        before = self._prefix(left)
        return up_to_right - before
