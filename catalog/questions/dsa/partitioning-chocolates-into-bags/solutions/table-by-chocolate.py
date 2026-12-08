def count_partitions(n: int, k: int) -> int:
    MOD = 10**9 + 7
    prev = [1] + [0] * k
    for i in range(1, n + 1):
        cur = [0] * (k + 1)
        for j in range(1, min(i, k) + 1):
            cur[j] = (j * prev[j] + prev[j - 1]) % MOD
        prev = cur
    return prev[k]
