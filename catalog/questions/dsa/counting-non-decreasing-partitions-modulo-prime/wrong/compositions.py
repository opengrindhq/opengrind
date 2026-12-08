def count_partitions(n: int, k: int) -> int:
    # Wrong on purpose: counts every ordered split into k positive sizes, ignoring the non-decreasing rule.
    MOD = 1000000007
    c = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(n + 1):
        c[i][0] = 1
        for j in range(1, i + 1):
            c[i][j] = (c[i - 1][j - 1] + c[i - 1][j]) % MOD
    return c[n - 1][k - 1]
