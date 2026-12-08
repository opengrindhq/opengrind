def is_self_crossing(distance: list[int]) -> bool:
    d = distance
    for i in range(3, len(d)):
        # The new leg cuts across the leg three back.
        if d[i] >= d[i - 2] and d[i - 1] <= d[i - 3]:
            return True
        # The new leg lands on the leg four back, closing a loop.
        if i >= 4 and d[i - 1] == d[i - 3] and d[i] + d[i - 4] >= d[i - 2]:
            return True
        # The new leg wraps around and crosses the leg five back.
        if i >= 5 and d[i - 2] >= d[i - 4] and d[i - 1] <= d[i - 3] and d[i - 1] + d[i - 5] >= d[i - 3] and d[i] + d[i - 4] >= d[i - 2]:
            return True
    return False
