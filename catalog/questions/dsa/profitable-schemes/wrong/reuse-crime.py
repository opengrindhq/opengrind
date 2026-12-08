MOD = 10 ** 9 + 7


def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    # Wrong on purpose: fills the table in increasing order of members, so a crime can be added again
    # to a set that already holds it.
    ways = [[1 if k == 0 else 0 for k in range(min_profit + 1)] for _ in range(n + 1)]
    for g, p in zip(group, profit):
        for j in range(g, n + 1):
            for k in range(min_profit + 1):
                ways[j][k] = (ways[j][k] + ways[j - g][max(0, k - p)]) % MOD
    return ways[n][min_profit]
