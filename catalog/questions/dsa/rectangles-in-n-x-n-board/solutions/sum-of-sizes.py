MOD = 1000000007


def count_non_square_rectangles(n: int) -> int:
    total = 0
    for h in range(1, n + 1):
        for w in range(1, n + 1):
            if h != w:
                total += (n - h + 1) * (n - w + 1)
    return total % MOD
