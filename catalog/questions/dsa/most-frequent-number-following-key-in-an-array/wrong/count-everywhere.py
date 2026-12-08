from collections import Counter


def most_frequent(nums: list[int], key: int) -> int:
    # Wrong on purpose: counts every occurrence of each value, ignoring what comes before it.
    counts = Counter(nums)
    del counts[key]
    return counts.most_common(1)[0][0]
