import math


def min_moves2(nums: list[int]) -> int:
    best = math.inf
    # One of the numbers in the list is always a best target, so try each one.
    for target in nums:
        total = 0
        for x in nums:
            walk = abs(x - target)
            total += walk
        best = min(best, total)
    return best
