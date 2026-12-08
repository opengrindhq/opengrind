from collections import Counter


def count_nice_pairs(nums):
    # Wrong on purpose: groups by the sum with the reversal, not by the difference.
    keys = Counter(x + int(str(x)[::-1]) for x in nums)
    return sum(c * (c - 1) // 2 for c in keys.values()) % 1_000_000_007
