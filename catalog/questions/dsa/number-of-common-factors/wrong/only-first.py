def common_factors(a: int, b: int) -> int:
    # Wrong on purpose: counts the factors of a only, and never checks b.
    count = 0
    for x in range(1, min(a, b) + 1):
        if a % x == 0:
            count += 1
    return count
