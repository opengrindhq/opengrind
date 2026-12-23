def min_cost_climbing_stairs(cost: list[int]) -> int:
    # The least paid to stand two steps below and one step below the step being worked out.
    below_two, below_one = 0, 0
    for i in range(2, len(cost) + 1):
        from_one = below_one + cost[i - 1]
        from_two = below_two + cost[i - 2]
        total = min(from_one, from_two)
        below_two = below_one
        below_one = total
    return below_one
