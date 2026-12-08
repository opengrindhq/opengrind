def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    # Wrong on purpose: counts horizontal and vertical steps separately, as if diagonal moves were not allowed.
    return abs(fx - sx) + abs(fy - sy) <= t
