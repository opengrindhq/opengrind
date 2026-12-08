from collections import Counter


def get_largest_outlier(nums: list[int]) -> int:
    counts = Counter(nums)
    total = sum(nums)
    best = None
    for t, c in counts.items():
        # If t is the sum element, the outlier is forced to be total - 2t and must be another element.
        outlier = total - 2 * t
        if outlier in counts and (outlier != t or c >= 2):
            if best is None or outlier > best:
                best = outlier
    return best
