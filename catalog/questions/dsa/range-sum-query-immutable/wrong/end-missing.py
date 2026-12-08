class NumArray:
    def __init__(self, nums: list[int]):
        # Wrong on purpose: the total at the right end is read before that end's number is added.
        self.totals = [0]
        for x in nums:
            self.totals.append(self.totals[-1] + x)

    def sum_range(self, left: int, right: int) -> int:
        return self.totals[right] - self.totals[left]
