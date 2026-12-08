def min_max_connections(m: int, n: int) -> list[int]:
    # Wrong on purpose: every colony gets m // n houses and the leftover houses are ignored.
    q = m // n
    lo = n * (q * (q - 1) // 2)
    big = m - n + 1
    hi = big * (big - 1) // 2
    return [lo, hi]
