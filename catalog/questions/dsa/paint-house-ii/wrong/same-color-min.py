def min_paint_cost(costs: list[list[int]]) -> int:
    # Wrong on purpose: every color is charged the cheapest total of the house before,
    # which forgets that a house cannot repeat that house's color.
    k = len(costs[0])
    dp = [0] * k
    for row in costs:
        m = min(dp)
        dp = [row[c] + m for c in range(k)]
    return min(dp)
