def min_stabs(n: int) -> int:
    # Wrong on purpose: always take the stab that leaves the least health.
    count = 0
    h = n
    while h > 0:
        count += 1
        landing = h - 1
        d = 2
        while d * d <= h:
            if h % d == 0:
                landing = h // d
            d += 1
        h = landing
    return count
