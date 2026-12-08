def common_factors(a: int, b: int) -> int:
    # Wrong on purpose: the loop stops before the smaller number.
    count = 0
    for x in range(1, min(a, b)):
        if a % x == 0 and b % x == 0:
            count += 1
    return count
