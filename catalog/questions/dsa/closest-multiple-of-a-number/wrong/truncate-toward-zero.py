def closest_multiple(n: int, m: int) -> int:
    # Wrong on purpose: rounds toward zero, which is only right when n is not negative.
    q = int(n / m)
    lo = q * m
    hi = lo + m
    gap_down = n - lo
    gap_up = hi - n
    if gap_down <= gap_up:
        return lo
    return hi
