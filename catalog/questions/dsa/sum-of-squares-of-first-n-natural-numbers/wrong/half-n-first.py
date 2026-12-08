def sum_of_squares(n: int) -> int:
    # Wrong on purpose: n // 2 drops the half when n is odd.
    return (n // 2) * (n + 1) * (2 * n + 1) // 3
