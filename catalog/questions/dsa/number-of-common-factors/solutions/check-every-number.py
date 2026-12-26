def common_factors(a: int, b: int) -> int:
    smaller = min(a, b)
    count = 0
    for x in range(1, smaller + 1):
        remainder_a = a % x
        remainder_b = b % x
        if remainder_a == 0 and remainder_b == 0:
            count += 1
    return count
