import math


def max_gcd_pair(nums: list[int]) -> int:
    # Wrong on purpose: drop duplicate values before checking pairs.
    vals = sorted(set(nums))
    best = 1
    for i in range(len(vals)):
        for j in range(i + 1, len(vals)):
            best = max(best, math.gcd(vals[i], vals[j]))
    return best
