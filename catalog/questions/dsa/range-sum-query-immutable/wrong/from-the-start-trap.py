class NumArray:
    def __init__(self, nums: list[int]):
        # Wrong on purpose: running totals with no leading zero, so a range starting at index 0 looks up index -1.
        self.running = []
        total = 0
        for x in nums:
            total += x
            self.running.append(total)

    def sum_range(self, left: int, right: int) -> int:
        up_to_right = self.running[right]
        before = self.running[left - 1]
        return up_to_right - before
