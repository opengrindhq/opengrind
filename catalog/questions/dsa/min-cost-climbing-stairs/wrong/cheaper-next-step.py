def min_cost_climbing_stairs(cost: list[int]) -> int:
    # Wrong on purpose: from each step, it moves toward whichever of the next two steps is cheaper.
    n = len(cost)
    i = 0 if cost[0] <= cost[1] else 1
    total = 0
    while i < n:
        total += cost[i]
        options = [i + 1] if i + 2 > n else [i + 1, i + 2]
        i = min(options, key=lambda j: cost[j] if j < n else 0)
    return total
