def common_factors(a: int, b: int) -> int:
    # Wrong on purpose: tests whether x divides a, and never whether it divides b.
    smaller = min(a, b)
    count = 0
    for x in range(1, smaller + 1):
        remainder_a = a % x
        if remainder_a == 0:
            count += 1
    return count
