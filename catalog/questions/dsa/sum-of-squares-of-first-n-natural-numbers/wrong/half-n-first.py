def sum_of_squares(n: int) -> int:
    # Wrong on purpose: n // 2 drops the half when n is odd, so half a row of boxes is lost.
    return (n // 2) * (n + 1) * (2 * n + 1) // 3
