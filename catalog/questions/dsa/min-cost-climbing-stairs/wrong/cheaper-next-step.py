def min_cost_climbing_stairs(cost: list[int]) -> int:
    # Wrong on purpose: from each step, it moves toward whichever of the next two steps is cheaper.
    n = len(cost)
    i = 0 if cost[0] <= cost[1] else 1
    total = 0
    while i < n:
        here = i
        total += cost[here]
        options = [here + 1] if here + 2 > n else [here + 1, here + 2]
        i = min(options, key=lambda j: cost[j] if j < n else 0)
    return total
