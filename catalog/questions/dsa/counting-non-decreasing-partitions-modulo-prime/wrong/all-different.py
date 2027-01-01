def count_partitions(n: int, k: int) -> int:
    # Wrong on purpose: makes each group strictly bigger than the one before, so equal groups are lost.
    MOD = 1000000007
    table = [[0] * (k + 1) for _ in range(n + 1)]
    table[0][0] = 1
    for total in range(1, n + 1):
        for groups in range(1, min(total, k) + 1):
            table[total][groups] = (table[total - groups][groups - 1] + table[total - groups][groups]) % MOD
    return table[n][k]
