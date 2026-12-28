MOD = 1000000007


def count_non_square_rectangles(n: int) -> int:
    total = 0
    for h in range(1, n + 1):
        for w in range(1, n + 1):
            if h != w:
                down = n - h + 1
                across = n - w + 1
                places = down * across
                total += places
    return total % MOD
