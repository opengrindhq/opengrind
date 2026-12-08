def min_cost_climbing_stairs(cost: list[int]) -> int:
    # Wrong on purpose: every step is climbed one at a time, so every fee from the start is paid.
    return min(sum(cost[0:]), sum(cost[1:]))
