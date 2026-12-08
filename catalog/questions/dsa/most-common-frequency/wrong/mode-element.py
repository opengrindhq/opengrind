from collections import Counter


def most_common_frequency(nums: list[int]) -> int:
    # Wrong on purpose: returns the value that appears most, not a count.
    counts = Counter(nums)
    return min(counts, key=lambda v: (-counts[v], v))
