from itertools import combinations


def minimum_difference(nums):
    total = sum(nums)
    n = len(nums) // 2
    best = None
    for first in combinations(range(len(nums)), n):
        gap = abs(total - 2 * sum(nums[i] for i in first))
        if best is None or gap < best:
            best = gap
    return best
