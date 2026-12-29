def min_max_connections(m: int, n: int) -> list[int]:
    # Fewest: r colonies hold q + 1 houses, the other n - r hold q.
    q, r = divmod(m, n)
    lo = r * ((q + 1) * q // 2) + (n - r) * (q * (q - 1) // 2)
    # Most: n - 1 colonies hold one house, and one colony holds the rest.
    big = m - n + 1
    hi = big * (big - 1) // 2
    return [lo, hi]
