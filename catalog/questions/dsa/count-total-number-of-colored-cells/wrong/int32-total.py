def colored_cells(n: int) -> int:
    # Wrong on purpose: the total is held in a signed 32-bit integer, so it wraps past 2^31 - 1.
    total = 2 * n * n - 2 * n + 1
    return (total + 2**31) % 2**32 - 2**31
