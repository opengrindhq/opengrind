def count_distinct_lcm_quotients(a: int) -> int:
    if a == 0:
        return 1
    count = 0
    for d in range(1, a + 1):
        remainder = a % d
        if remainder == 0:
            count += 1
    return count
