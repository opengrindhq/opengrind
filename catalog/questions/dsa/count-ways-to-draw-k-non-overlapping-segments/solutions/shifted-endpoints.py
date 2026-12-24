def count_segment_sets(n: int, k: int) -> int:
    MOD = 10**9 + 7
    top = n + k - 1
    # row[j] = C(i, j) for the current i, built with Pascal's rule.
    row = [0] * (top + 1)
    row[0] = 1
    for i in range(1, top + 1):
        for j in range(i, 0, -1):
            row[j] = (row[j] + row[j - 1]) % MOD
    return row[2 * k]
