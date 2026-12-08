from bisect import bisect_right


def make_array_increasing(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: keep every value that still fits, and change one only when it is forced to.
    values = sorted(set(arr2))
    prev, changes = -1, 0
    for x in arr1:
        if x > prev:
            prev = x
        else:
            i = bisect_right(values, prev)
            if i == len(values):
                return -1
            prev = values[i]
            changes += 1
    return changes
