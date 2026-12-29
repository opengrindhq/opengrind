def min_costs(cost: list[int], features: list[int]) -> list[int]:
    n = len(cost)
    INF = 10 ** 9
    # dp[j][m] is the cheapest total of j models whose masks combine to m.
    dp = [[INF] * 4 for _ in range(n + 1)]
    dp[0][0] = 0
    for i in range(n):
        c, f = cost[i], features[i]
        # Going downward on j means model i is never counted twice.
        for j in range(i, -1, -1):
            for m in range(4):
                base = dp[j][m]
                if base < INF:
                    nm = m | f
                    old = dp[j + 1][nm]
                    total = base + c
                    dp[j + 1][nm] = kept = min(old, total)
    result = []
    for k in range(1, n + 1):
        best = dp[k][3]
        result.append(best if best < INF else -1)
    return result
