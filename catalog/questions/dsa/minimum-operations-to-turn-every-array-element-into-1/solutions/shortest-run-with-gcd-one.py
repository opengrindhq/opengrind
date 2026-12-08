from math import gcd


def min_operations(nums):
    n = len(nums)
    ones = nums.count(1)
    if ones:
        return n - ones

    best = n + 1
    for start in range(n):
        g = 0
        for end in range(start, n):
            g = gcd(g, nums[end])
            if g == 1:
                best = min(best, end - start + 1)
                break
    if best > n:
        return -1
    return best - 1 + n - 1
