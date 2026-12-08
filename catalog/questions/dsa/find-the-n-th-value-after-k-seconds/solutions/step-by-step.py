def value_after_k_seconds(n, k):
    MOD = 1000000007
    cells = [1] * n
    for _ in range(k):
        running = 0
        for i in range(n):
            running = (running + cells[i]) % MOD
            cells[i] = running
    return cells[n - 1]
