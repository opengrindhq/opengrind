def min_cost_climbing_stairs(cost: list[int]) -> int:
    # Wrong on purpose: the climber is assumed to always begin on step 0.
    n = len(cost)
    best = [0] * (n + 1)
    best[1] = cost[0]
    for i in range(2, n + 1):
        best[i] = min(best[i - 1] + cost[i - 1], best[i - 2] + cost[i - 2])
    return best[n]
