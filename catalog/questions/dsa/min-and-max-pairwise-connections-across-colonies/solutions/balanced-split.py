def min_max_connections(m: int, n: int) -> list[int]:
    q, r = divmod(m, n)
    lo = r * ((q + 1) * q // 2) + (n - r) * (q * (q - 1) // 2)
    big = m - n + 1
    hi = big * (big - 1) // 2
    return [lo, hi]
