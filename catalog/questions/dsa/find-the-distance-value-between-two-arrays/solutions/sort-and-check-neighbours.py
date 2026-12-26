from bisect import bisect_left


def find_the_distance_value(arr1: list[int], arr2: list[int], d: int) -> int:
    ordered = sorted(arr2)
    count = 0
    for x in arr1:
        # The first entry at or above x. pos is len(ordered) when there is none.
        pos = bisect_left(ordered, x)
        clear = True
        # Only the entry on each side of x can be the nearest one.
        if pos < len(ordered):
            gap_above = ordered[pos] - x
            if gap_above <= d:
                clear = False
        if pos > 0:
            gap_below = x - ordered[pos - 1]
            if gap_below <= d:
                clear = False
        if clear:
            count += 1
    return count
