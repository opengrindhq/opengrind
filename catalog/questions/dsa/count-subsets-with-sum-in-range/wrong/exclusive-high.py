from bisect import bisect_left


def subset_sums(items):
    sums = [0]
    for x in items:
        sums += [s + x for s in sums]
    return sums


def count_subsets(values, low, high):
    # Wrong on purpose: the upper bound is treated as exclusive, so a subset summing to exactly high is missed.
    half = len(values) // 2
    left = subset_sums(values[:half])
    right = sorted(subset_sums(values[half:]))
    total = 0
    for s in left:
        least, most = low - s, high - s
        first = bisect_left(right, least)
        past = bisect_left(right, most)
        matches = past - first
        total += matches
    return total
