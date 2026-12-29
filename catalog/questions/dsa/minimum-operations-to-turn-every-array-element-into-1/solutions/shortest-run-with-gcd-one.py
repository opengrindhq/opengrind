from math import gcd


def min_operations(nums):
    n = len(nums)
    ones = 0
    for x in nums:
        if x == 1:
            ones += 1
    if ones > 0:
        return n - ones

    best = n + 1  # longer than any run, so it means none found yet
    for start in range(n):
        g = 0
        for end in range(start, n):
            g = gcd(g, nums[end])
            if g == 1:
                length = end - start + 1
                best = min(best, length)
                break
    if best > n:
        return -1
    make = best - 1  # moves to make the first 1
    spread = n - 1  # one move for every other value
    return make + spread
