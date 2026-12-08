def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    dx = abs(fx - sx)
    dy = abs(fy - sy)
    if dx == 0 and dy == 0:
        return t != 1
    return t >= max(dx, dy)
