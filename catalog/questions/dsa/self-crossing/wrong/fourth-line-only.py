def is_self_crossing(distance: list[int]) -> bool:
    # Wrong on purpose: only the cut-across pattern is checked; the loop and spiral patterns are missing.
    d = distance
    for i in range(3, len(d)):
        if d[i] >= d[i - 2] and d[i - 1] <= d[i - 3]:
            return True
    return False
