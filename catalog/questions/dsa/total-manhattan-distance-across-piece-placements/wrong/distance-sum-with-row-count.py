MOD = 10**9 + 7


def distance_sum(m: int, n: int, k: int) -> int:
    # Wrong on purpose: the column term is worked out with the row count where the column count belongs.
    cells = m * n
    ordered = n * n * (m * (m * m - 1) // 3) + n * n * (m * (n * n - 1) // 3)
    pair_total = ordered // 2
    num, den = 1, 1
    for i in range(k - 2):
        num = num * (cells - 2 - i) % MOD
        den = den * (i + 1) % MOD
    ways = num * pow(den, MOD - 2, MOD) % MOD
    return pair_total % MOD * ways % MOD
