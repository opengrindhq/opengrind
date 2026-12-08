def min_cost_climbing_stairs(cost: list[int]) -> int:
    below_two, below_one = 0, 0
    for i in range(2, len(cost) + 1):
        # The cheapest total to reach step i comes from the step below it or the one below that.
        below_two, below_one = below_one, min(below_one + cost[i - 1], below_two + cost[i - 2])
    return below_one
