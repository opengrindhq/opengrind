def count_distinct_lcm_quotients(a: int) -> int:
    if a == 0:
        return 1
    return sum(1 for d in range(1, a + 1) if a % d == 0)
