from bisect import bisect_left, bisect_right


def subset_sums(items):
    sums = [0]
    for x in items:
        sums += [s + x for s in sums]
    return sums


def count_subsets(values, low, high):
    # Wrong on purpose: each half keeps one copy of a repeated sum, so subsets with equal sums are counted once.
    half = len(values) // 2
    left = set(subset_sums(values[:half]))
    right = sorted(set(subset_sums(values[half:])))
    total = 0
    for s in left:
        least, most = low - s, high - s
        first = bisect_left(right, least)
        past = bisect_right(right, most)
        matches = past - first
        total += matches
    return total
