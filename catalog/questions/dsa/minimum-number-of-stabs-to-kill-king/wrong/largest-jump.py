def min_stabs(n: int) -> int:
    # Wrong on purpose: always jump by the smallest factor, landing on the largest reachable health.
    count = 0
    h = n
    while h > 0:
        count += 1
        p = 2
        while p * p <= h and h % p != 0:
            p += 1
        if p * p <= h:
            h = h // p
        else:
            h -= 1
    return count
