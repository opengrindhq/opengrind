"""Accepts any array that could have produced nums: some k above zero must make the lower and higher numbers,
together, exactly the numbers in nums."""
from collections import Counter


def check(args, expected, actual):
    nums = args["nums"]
    if not isinstance(actual, list) or not actual or 2 * len(actual) != len(nums):
        return False
    want = Counter(nums)
    lowest = min(nums)
    # The smallest number is an arr value minus k, and the smallest higher number is that plus 2k, so k is
    # half the gap from the smallest number to some number in nums.
    for high in set(nums):
        gap = high - lowest
        if gap <= 0 or gap % 2:
            continue
        k = gap // 2
        if Counter([a - k for a in actual] + [a + k for a in actual]) == want:
            return True
    return False
