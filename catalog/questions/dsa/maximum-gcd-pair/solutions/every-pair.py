import math


def max_gcd_pair(nums: list[int]) -> int:
    best = 1
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            best = max(best, math.gcd(nums[i], nums[j]))
    return best
