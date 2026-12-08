from collections import Counter


def most_common_frequency(nums: list[int]) -> int:
    # Wrong on purpose: on a tie between counts, picks the larger count.
    by_count = Counter(Counter(nums).values())
    return max(by_count, key=lambda f: (by_count[f], f))
