from collections import Counter


def maximum_length(nums: list[int], k: int) -> int:
    # Wrong on purpose: reads the rule as "every value has the same remainder" instead of "every pair does".
    return max(Counter(v % k for v in nums).values())
