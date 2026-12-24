class NumArray:
    def __init__(self, nums: list[int]):
        self.nums = list(nums)
        self.totals = []
        self._rebuild()

    def _rebuild(self) -> None:
        self.totals = []
        running = 0
        for x in self.nums:
            running += x
            self.totals.append(running)

    def update(self, index: int, val: int) -> None:
        self.nums[index] = val
        self._rebuild()

    def sum_range(self, left: int, right: int) -> int:
        up_to_right = self.totals[right]
        before = self.totals[left - 1] if left > 0 else 0
        return up_to_right - before
