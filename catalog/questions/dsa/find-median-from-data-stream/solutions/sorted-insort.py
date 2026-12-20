import bisect


class MedianFinder:
    def __init__(self):
        self.nums = []  # kept in ascending order

    def add_num(self, num):
        # Binary search finds the place; every number after it shifts one right.
        at = bisect.bisect_right(self.nums, num)
        self.nums.insert(at, num)

    def find_median(self):
        mid = len(self.nums) // 2
        if len(self.nums) % 2:
            return float(self.nums[mid])
        return (self.nums[mid - 1] + self.nums[mid]) / 2
