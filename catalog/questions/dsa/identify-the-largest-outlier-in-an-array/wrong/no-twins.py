from collections import Counter


def get_largest_outlier(nums: list[int]) -> int:
    # Wrong on purpose: a candidate outlier is refused whenever it has the same value as the sum element.
    counts = Counter(nums)
    total = sum(nums)
    best = None
    for t in counts:
        outlier = total - 2 * t
        if outlier in counts and outlier != t:
            if best is None or outlier > best:
                best = outlier
    return best
