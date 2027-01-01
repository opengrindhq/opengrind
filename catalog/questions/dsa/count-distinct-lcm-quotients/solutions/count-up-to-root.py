def count_distinct_lcm_quotients(a: int) -> int:
    if a == 0:
        return 1
    count = 0
    d = 1
    while d * d <= a:
        if a % d == 0:
            partner = a // d
            count += 1 if partner == d else 2
        d += 1
    return count
