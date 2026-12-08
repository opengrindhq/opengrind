from math import gcd


def count_distinct_gcds(nums: list[int]) -> int:
    # For each candidate d, scan the whole array for the values divisible by d.
    count = 0
    for d in range(1, max(nums) + 1):
        g = 0
        for x in nums:
            if x % d == 0:
                g = gcd(g, x)
        if g == d:
            count += 1
    return count
