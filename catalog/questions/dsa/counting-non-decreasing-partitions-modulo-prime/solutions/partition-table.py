MOD = 1000000007


def count_partitions(n: int, k: int) -> int:
    # table[total][groups]: ways to split total into that many groups, sizes never decreasing
    table = [[0] * (k + 1) for _ in range(n + 1)]
    table[0][0] = 1
    for total in range(1, n + 1):
        for groups in range(1, min(total, k) + 1):
            starts_with_one = table[total - 1][groups - 1]  # drop the group of 1
            all_bigger = table[total - groups][groups]  # take 1 from every group
            ways = (starts_with_one + all_bigger) % MOD
            table[total][groups] = ways
    return table[n][k]
