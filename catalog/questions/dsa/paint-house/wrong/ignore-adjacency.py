def min_paint_cost(costs):
    # Wrong on purpose: takes the cheapest total of the house before, even when it used the same colour.
    best = list(costs[0])
    for row in costs[1:]:
        best = [row[c] + min(best) for c in range(3)]
    return min(best)
