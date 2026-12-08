def count_distinct_lcm_quotients(a: int) -> int:
    # Wrong on purpose: a perfect square's square root is counted twice.
    if a == 0:
        return 1
    count = 0
    d = 1
    while d * d <= a:
        if a % d == 0:
            count += 2
        d += 1
    return count
