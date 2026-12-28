MOD = 1000000007


def count_non_square_rectangles(n: int) -> int:
    pairs = n * (n + 1) // 2
    total = pairs * pairs
    squares = n * (n + 1) * (2 * n + 1) // 6
    return (total - squares) % MOD
