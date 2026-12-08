MOD = 10 ** 9 + 7


def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    # Wrong on purpose: the member loop stops one short, so a crime can never use exactly j members
    # when j equals its own group size.
    ways = [[1 if k == 0 else 0 for k in range(min_profit + 1)] for _ in range(n + 1)]
    for g, p in zip(group, profit):
        for j in range(n, g, -1):
            for k in range(min_profit, -1, -1):
                ways[j][k] = (ways[j][k] + ways[j - g][max(0, k - p)]) % MOD
    return ways[n][min_profit]
