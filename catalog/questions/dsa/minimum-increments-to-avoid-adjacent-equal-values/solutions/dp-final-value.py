def min_increments(values: list[int]) -> int:
    # Each element ends at its own value plus 0, 1 or 2 raises; keep the cheapest cost for each choice.
    finals = [values[0], values[0] + 1, values[0] + 2]
    costs = [0, 1, 2]
    for x in values[1:]:
        new_costs = []
        for r in range(3):
            best = min(c for f, c in zip(finals, costs) if f != x + r)
            new_costs.append(best + r)
        finals = [x, x + 1, x + 2]
        costs = new_costs
    return min(costs)
