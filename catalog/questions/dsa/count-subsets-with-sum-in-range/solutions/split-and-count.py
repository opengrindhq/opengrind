from bisect import bisect_left, bisect_right


def subset_sums(items: list[int]) -> list[int]:
    sums = [0]
    for x in items:
        sums += [s + x for s in sums]
    return sums


def count_subsets(values: list[int], low: int, high: int) -> int:
    half = len(values) // 2
    left = subset_sums(values[:half])
    right = sorted(subset_sums(values[half:]))
    total = 0
    for s in left:
        least, most = low - s, high - s
        first = bisect_left(right, least)
        past = bisect_right(right, most)
        matches = past - first
        total += matches
    return total
