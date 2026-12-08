from collections import Counter


def count_nice_pairs(nums):
    # Wrong on purpose: right groups, but the total is never reduced modulo 1,000,000,007.
    keys = Counter(x - int(str(x)[::-1]) for x in nums)
    return sum(c * (c - 1) // 2 for c in keys.values())
