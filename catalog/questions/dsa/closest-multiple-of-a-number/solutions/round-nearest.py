def closest_multiple(n: int, m: int) -> int:
    lo = (n // m) * m
    hi = lo + m
    if n - lo <= hi - n:
        return lo
    return hi
