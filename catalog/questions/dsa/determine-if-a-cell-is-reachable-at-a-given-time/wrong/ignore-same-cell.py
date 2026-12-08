def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    # Wrong on purpose: never considers that the walker must move on every second.
    return max(abs(fx - sx), abs(fy - sy)) <= t
