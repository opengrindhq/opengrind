def is_self_crossing(distance: list[int]) -> bool:
    # Wrong on purpose: a leg at least as long as the leg two back is taken as a crossing, whatever the leg between does.
    d = distance
    for i in range(3, len(d)):
        if d[i] >= d[i - 2]:
            return True
    return False
