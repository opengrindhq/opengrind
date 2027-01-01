from math import gcd


def count_distinct_gcds(nums: list[int]) -> int:
    top = max(nums)
    count = 0
    for d in range(1, top + 1):
        # Scan the whole array for the values divisible by d.
        multiples = [x for x in nums if x % d == 0]
        g = gcd(*multiples)  # 0 when there are none
        if g == d:
            count += 1
    return count
