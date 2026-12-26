from bisect import bisect_left


def find_the_distance_value(arr1: list[int], arr2: list[int], d: int) -> int:
    # Wrong on purpose: only the entry above x is checked, never the entry below it.
    ordered = sorted(arr2)
    count = 0
    for x in arr1:
        pos = bisect_left(ordered, x)
        clear = True
        if pos < len(ordered):
            gap_above = ordered[pos] - x
            if gap_above <= d:
                clear = False
        if clear:
            count += 1
    return count
