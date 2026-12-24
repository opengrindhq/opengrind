def min_paint_cost(costs: list[list[int]]) -> int:
    k = len(costs[0])
    totals = [0] * k  # the least total so far, for each color of the last house painted
    for house, row in enumerate(costs):
        new_totals = []
        for color in range(k):
            # Each color looks at every other color of the house before.
            smallest = min(totals[other] for other in range(k) if other != color)
            total = row[color] + smallest
            new_totals.append(total)
        totals = new_totals
    cheapest = min(totals)
    return cheapest
