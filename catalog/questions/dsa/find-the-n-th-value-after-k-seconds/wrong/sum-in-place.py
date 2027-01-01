def value_after_k_seconds(n, k):
    MOD = 1000000007
    cells = [1] * n
    for _ in range(k):
        for i in range(n):
            cells[i] = sum(cells[: i + 1]) % MOD
    return cells[n - 1]
