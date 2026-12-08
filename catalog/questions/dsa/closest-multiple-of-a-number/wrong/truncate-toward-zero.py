def closest_multiple(n: int, m: int) -> int:
    # Wrong on purpose: rounds toward zero, which is only right when n is not negative.
    lo = int(n / m) * m
    hi = lo + m
    if n - lo <= hi - n:
        return lo
    return hi
