from itertools import combinations


def min_subset_for_max_or(arr: list[int]) -> int:
    # OR-ing in one more number never removes a bit, so the largest OR takes every number.
    total = 0
    for x in arr:
        total |= x
    # Every group of one size is tried before any larger group, so the first to reach total is the smallest.
    for size in range(len(arr) + 1):
        for group in combinations(arr, size):
            value = 0
            for v in group:
                value |= v
            if value == total:
                return size
    return len(arr)
