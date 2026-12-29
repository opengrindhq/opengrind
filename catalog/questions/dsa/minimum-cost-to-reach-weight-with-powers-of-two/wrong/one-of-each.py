def min_cost_to_reach(costs: list[int], min_weight: int) -> int:
    # Wrong on purpose: each kind may be bought only once, as in a 0/1 knapsack.
    INF = float("inf")
    best = [0] + [INF] * min_weight
    for i, c in enumerate(costs):
        step = 1 << i
        for total in range(min_weight, 0, -1):
            best[total] = min(best[total], c + best[max(0, total - step)])
    return -1 if best[min_weight] >= INF else best[min_weight]
