def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    # Wrong on purpose: adds the x gap and the y gap, as if diagonal moves were not allowed.
    return abs(fx - sx) + abs(fy - sy) <= t
