def min_paint_cost(costs):
    # Wrong on purpose: each house takes its cheapest colour that differs from the house before it.
    total, pick = 0, -1
    for row in costs:
        taken = pick  # the colour of the house before
        pick = min((c for c in range(3) if c != taken), key=lambda c: row[c])
        total += row[pick]
    return total
