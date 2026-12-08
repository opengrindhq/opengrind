from collections import Counter


def most_common_frequency(nums: list[int]) -> int:
    # Wrong on purpose: returns the biggest count any single value has.
    return max(Counter(nums).values())
