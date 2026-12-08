from bisect import bisect_left


def find_the_distance_value(arr1: list[int], arr2: list[int], d: int) -> int:
    ordered = sorted(arr2)
    count = 0
    for x in arr1:
        pos = bisect_left(ordered, x)
        clear = True
        # The two entries around the insertion point are the only candidates for being close.
        if pos < len(ordered) and ordered[pos] - x <= d:
            clear = False
        if pos > 0 and x - ordered[pos - 1] <= d:
            clear = False
        if clear:
            count += 1
    return count
