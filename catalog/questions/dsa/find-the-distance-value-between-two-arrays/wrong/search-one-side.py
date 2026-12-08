from bisect import bisect_left


def find_the_distance_value(arr1: list[int], arr2: list[int], d: int) -> int:
    # Wrong on purpose: only the first entry not below x is checked, never the one before it.
    ordered = sorted(arr2)
    count = 0
    for x in arr1:
        pos = bisect_left(ordered, x)
        if pos == len(ordered) or ordered[pos] - x > d:
            count += 1
    return count
