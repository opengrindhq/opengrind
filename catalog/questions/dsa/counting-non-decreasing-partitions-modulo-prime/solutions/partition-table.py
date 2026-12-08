MOD = 1000000007


def count_partitions(n: int, k: int) -> int:
    # table[i][j]: ways to write i as j non-decreasing positive sizes
    table = [[0] * (k + 1) for _ in range(n + 1)]
    table[0][0] = 1
    for i in range(1, n + 1):
        for j in range(1, min(i, k) + 1):
            table[i][j] = (table[i - 1][j - 1] + table[i - j][j]) % MOD
    return table[n][k]
