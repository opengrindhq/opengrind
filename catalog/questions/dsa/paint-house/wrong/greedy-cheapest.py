def min_paint_cost(costs):
    # Wrong on purpose: each house takes its cheapest colour that differs from the house before it.
    total, prev = 0, -1
    for row in costs:
        pick = min((c for c in range(3) if c != prev), key=lambda c: row[c])
        total += row[pick]
        prev = pick
    return total
