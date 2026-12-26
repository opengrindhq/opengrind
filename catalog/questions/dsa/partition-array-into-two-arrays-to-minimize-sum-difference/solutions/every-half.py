from itertools import combinations


def minimum_difference(nums):
    total = sum(nums)
    n = len(nums) // 2
    best = None
    for first in combinations(range(len(nums)), n):
        first_sum = sum(nums[i] for i in first)
        second_sum = total - first_sum
        gap = abs(first_sum - second_sum)
        if best is None or gap < best:
            best = gap
    return best
