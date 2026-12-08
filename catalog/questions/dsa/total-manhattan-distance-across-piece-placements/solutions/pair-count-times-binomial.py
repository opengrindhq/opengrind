MOD = 10**9 + 7


def distance_sum(m: int, n: int, k: int) -> int:
    cells = m * n
    # Distances summed over ordered pairs of cells, halved for unordered pairs. The row offsets and the
    # column offsets are summed separately.
    ordered = n * n * (m * (m * m - 1) // 3) + m * m * (n * (n * n - 1) // 3)
    pair_total = ordered // 2
    # Each pair of cells appears together in C(cells - 2, k - 2) placements.
    num, den = 1, 1
    for i in range(k - 2):
        num = num * (cells - 2 - i) % MOD
        den = den * (i + 1) % MOD
    ways = num * pow(den, MOD - 2, MOD) % MOD
    return pair_total % MOD * ways % MOD
