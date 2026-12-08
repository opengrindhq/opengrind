import math


def max_gcd_pair(nums: list[int]) -> int:
    # Wrong on purpose: only neighbouring positions are paired.
    best = 0
    for i in range(len(nums) - 1):
        best = max(best, math.gcd(nums[i], nums[i + 1]))
    return best
