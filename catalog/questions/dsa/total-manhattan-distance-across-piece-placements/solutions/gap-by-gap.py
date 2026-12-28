MOD = 10**9 + 7


def distance_sum(m: int, n: int, k: int) -> int:
    pair_total = 0
    for row_gap in range(1, m):
        row_pairs = m - row_gap  # pairs of rows this far apart
        cell_pairs = row_pairs * n * n  # any column at each end
        adds = row_gap * cell_pairs
        pair_total += adds
    for column_gap in range(1, n):
        column_pairs = n - column_gap  # pairs of columns this far apart
        cell_pairs = column_pairs * m * m  # any row at each end
        adds = column_gap * cell_pairs
        pair_total += adds

    # Two pieces sit on a pair of cells. The rest go on the free cells: C(free, rest) ways.
    free, rest = m * n - 2, k - 2
    top, bottom = 1, 1
    for i in range(rest):
        top = top * (free - i) % MOD
        bottom = bottom * (i + 1) % MOD
    ways = top * pow(bottom, MOD - 2, MOD) % MOD
    return pair_total % MOD * ways % MOD
