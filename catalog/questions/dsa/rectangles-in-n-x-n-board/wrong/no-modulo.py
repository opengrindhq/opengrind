def count_non_square_rectangles(n: int) -> int:
    # Wrong on purpose: the modulo is never applied.
    pairs = n * (n + 1) // 2
    squares = n * (n + 1) * (2 * n + 1) // 6
    return pairs * pairs - squares
