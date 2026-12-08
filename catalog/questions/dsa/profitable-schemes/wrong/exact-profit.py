MOD = 10 ** 9 + 7


def profitable_schemes(n: int, min_profit: int, group: list[int], profit: list[int]) -> int:
    # Wrong on purpose: counts only the schemes whose profit is exactly min_profit, not at least.
    total = sum(profit)
    if min_profit > total:
        return 0
    exact = [[0] * (total + 1) for _ in range(n + 1)]
    for j in range(n + 1):
        exact[j][0] = 1
    for g, p in zip(group, profit):
        for j in range(n, g - 1, -1):
            for t in range(total, p - 1, -1):
                exact[j][t] = (exact[j][t] + exact[j - g][t - p]) % MOD
    return exact[n][min_profit]
