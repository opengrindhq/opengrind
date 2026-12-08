def is_self_crossing(distance: list[int]) -> bool:
    # Wrong on purpose: the cut-across and loop patterns are checked, the wrap-around pattern is missing.
    d = distance
    for i in range(3, len(d)):
        if d[i] >= d[i - 2] and d[i - 1] <= d[i - 3]:
            return True
        if i >= 4 and d[i - 1] == d[i - 3] and d[i] + d[i - 4] >= d[i - 2]:
            return True
    return False
