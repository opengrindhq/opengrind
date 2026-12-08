def min_subset_difference(arr: list[int]) -> int:
    # Wrong on purpose: sort largest first and put each element into the lighter group.
    a = b = 0
    for x in sorted(arr, reverse=True):
        if a <= b:
            a += x
        else:
            b += x
    return abs(a - b)
