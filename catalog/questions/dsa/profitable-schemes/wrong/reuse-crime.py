def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    # Wrong on purpose: fills the rows from few members to many, so a crime can be added again
    # to a set that already holds it.
    MOD = 10 ** 9 + 7
    ways = [[1] + [0] * min_profit for _ in range(n + 1)]
    for i in range(len(group)):
        g, p = group[i], profit[i]
        for j in range(g, n + 1):
            left = j - g
            leave = ways[j]
            take = [ways[left][max(0, k - p)] for k in range(min_profit + 1)]
            ways[j] = [(leave[k] + take[k]) % MOD for k in range(min_profit + 1)]
    return ways[n][min_profit]
