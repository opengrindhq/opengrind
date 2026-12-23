class NumArray:
    def __init__(self, nums: list[int]):
        # totals[k] is the sum of the first k numbers, so totals[0] is zero.
        self.totals = [0]
        for x in nums:
            self.totals.append(self.totals[-1] + x)

    def sum_range(self, left: int, right: int) -> int:
        up_to_right = self.totals[right + 1]
        before = self.totals[left]
        return up_to_right - before
