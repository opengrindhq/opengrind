def count_partitions(n: int, k: int) -> int:
    MOD = 10**9 + 7
    start = [1] + [0] * k  # no chocolates: one way with no bags
    prev = start
    for i in range(1, n + 1):
        cur = [0] * (k + 1)
        for j in range(1, min(i, k) + 1):
            joined = j * prev[j]  # chocolate i joins one of the j bags
            alone = prev[j - 1]  # chocolate i gets its own bag
            ways = (joined + alone) % MOD
            cur[j] = ways
        prev = cur
    return prev[k]
