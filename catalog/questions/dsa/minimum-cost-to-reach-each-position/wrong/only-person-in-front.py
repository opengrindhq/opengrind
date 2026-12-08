def min_costs(cost: list[int]) -> list[int]:
    # Wrong on purpose: each position takes the cheaper of its own fee and the fee just ahead, ignoring people further ahead.
    return [cost[0]] + [min(cost[i], cost[i - 1]) for i in range(1, len(cost))]
