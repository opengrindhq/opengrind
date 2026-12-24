def min_paint_cost(costs: list[list[int]]) -> int:
    # Wrong on purpose: each house takes the cheapest color that differs from the house before.
    total, pick = 0, -1
    for house, row in enumerate(costs):
        taken = pick
        pick = min((color for color in range(len(row)) if color != taken), key=lambda color: row[color])
        total += row[pick]
    return total
