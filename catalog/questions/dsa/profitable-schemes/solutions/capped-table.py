def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    MOD = 10 ** 9 + 7
    # ways[j][k]: schemes that use at most j members and earn at least k, with k capped at min_profit.
    ways = [[1 if k == 0 else 0 for k in range(min_profit + 1)] for _ in range(n + 1)]
    for g, p in zip(group, profit):
        # Going down in j means a crime is added to a set that didn't include it yet.
        for j in range(n, g - 1, -1):
            for k in range(min_profit, -1, -1):
                ways[j][k] = (ways[j][k] + ways[j - g][max(0, k - p)]) % MOD
    return ways[n][min_profit]
