def closest_multiple(n: int, m: int) -> int:
    q = n // m  # // rounds down, for a negative n too
    lo = q * m
    hi = lo + m
    gap_down = n - lo
    gap_up = hi - n
    if gap_down <= gap_up:
        return lo
    return hi
