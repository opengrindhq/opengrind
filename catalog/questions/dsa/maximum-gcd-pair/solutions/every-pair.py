import math


def max_gcd_pair(nums: list[int]) -> int:
    best = 1
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            g = math.gcd(nums[i], nums[j])
            best = max(best, g)
    return best
