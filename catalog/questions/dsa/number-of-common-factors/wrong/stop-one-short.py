def common_factors(a: int, b: int) -> int:
    # Wrong on purpose: the loop ends before it tests the smaller number.
    smaller = min(a, b)
    count = 0
    for x in range(1, smaller):
        remainder_a = a % x
        remainder_b = b % x
        if remainder_a == 0 and remainder_b == 0:
            count += 1
    return count
