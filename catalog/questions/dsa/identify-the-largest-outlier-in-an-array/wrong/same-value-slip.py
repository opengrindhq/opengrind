from collections import Counter


def get_largest_outlier(nums: list[int]) -> int:
    # Wrong on purpose: a candidate outlier is accepted whenever its value appears, even if that single copy is the sum element.
    counts = Counter(nums)
    total = sum(nums)
    best = None
    for t in counts:
        outlier = total - 2 * t
        if outlier in counts:
            if best is None or outlier > best:
                best = outlier
    return best
