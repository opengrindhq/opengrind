def sum_of_squares(n: int) -> int:
    # Wrong on purpose: the running total is kept as a 32-bit signed integer.
    total = 0
    for i in range(1, n + 1):
        total = (total + i * i + 2**31) % 2**32 - 2**31
    return total
