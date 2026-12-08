def sum_max_min(arr: list[int]) -> int:
    # Wrong on purpose: the running values start at zero, not at the first element.
    lo = hi = 0
    for x in arr:
        if x < lo:
            lo = x
        elif x > hi:
            hi = x
    return lo + hi
