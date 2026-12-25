def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    # Wrong on purpose: measures the straight-line distance, as if a diagonal move cost more than one second.
    dx = fx - sx
    dy = fy - sy
    return dx * dx + dy * dy <= t * t
