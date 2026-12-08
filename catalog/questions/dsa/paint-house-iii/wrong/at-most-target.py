def min_cost(houses: list[int], cost: list[list[int]], m: int, n: int, target: int) -> int:
    # Wrong on purpose: accepts any painting with at most the target number of neighborhoods.
    INF = float("inf")

    def price(i, colour):
        if houses[i] == 0:
            return cost[i][colour - 1]
        return 0 if houses[i] == colour else INF

    dp = [[INF] * (target + 1) for _ in range(n + 1)]
    for c in range(1, n + 1):
        dp[c][1] = price(0, c)
    for i in range(1, m):
        nxt = [[INF] * (target + 1) for _ in range(n + 1)]
        for k in range(1, target + 1):
            for c in range(1, n + 1):
                p = price(i, c)
                if p == INF:
                    continue
                best = dp[c][k]
                if k > 1:
                    best = min(best, min((dp[d][k - 1] for d in range(1, n + 1) if d != c), default=INF))
                if best < INF:
                    nxt[c][k] = p + best
        dp = nxt
    answer = min(dp[c][k] for c in range(1, n + 1) for k in range(1, target + 1))
    return -1 if answer == INF else answer
