def count_partitions(n: int, k: int) -> int:
    # Wrong on purpose: lets a group be empty, so it also counts the splits into fewer than k groups.
    MOD = 1000000007
    table = [[0] * (k + 1) for _ in range(n + 1)]
    for groups in range(k + 1):
        table[0][groups] = 1
    for total in range(1, n + 1):
        for groups in range(1, k + 1):
            table[total][groups] = table[total][groups - 1]
            if total >= groups:
                table[total][groups] = (table[total][groups] + table[total - groups][groups]) % MOD
    return table[n][k]
