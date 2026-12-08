def min_cost(houses: list[int], cost: list[list[int]], m: int, n: int, target: int) -> int:
    INF = float("inf")

    def price(i, colour):
        if houses[i] == 0:
            return cost[i][colour - 1]
        return 0 if houses[i] == colour else INF

    # dp[c][k]: cheapest painting of the houses so far, the last one in colour c, with exactly k runs.
    dp = [[INF] * (target + 1) for _ in range(n + 1)]
    for c in range(1, n + 1):
        dp[c][1] = price(0, c)
    for i in range(1, m):
        nxt = [[INF] * (target + 1) for _ in range(n + 1)]
        for k in range(1, target + 1):
            # The cheapest colour to finish k - 1 runs in, so a new run can start in any other colour.
            if k > 1:
                cheapest = min(range(1, n + 1), key=lambda d: dp[d][k - 1])
                others = [dp[d][k - 1] for d in range(1, n + 1) if d != cheapest]
            for c in range(1, n + 1):
                p = price(i, c)
                if p == INF:
                    continue
                best = dp[c][k]
                if k > 1:
                    best = min(best, min(others, default=INF) if c == cheapest else dp[cheapest][k - 1])
                if best < INF:
                    nxt[c][k] = p + best
        dp = nxt
    answer = min(dp[c][target] for c in range(1, n + 1))
    return -1 if answer == INF else answer
