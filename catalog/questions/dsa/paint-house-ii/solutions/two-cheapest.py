def min_paint_cost(costs: list[list[int]]) -> int:
    k = len(costs[0])
    # The house before: its cheapest total, that total's color, and the cheapest total in any other color.
    low, low_color, second = 0, -1, 0
    for house, row in enumerate(costs):
        totals = [cost + (second if color == low_color else low) for color, cost in enumerate(row)]
        low_color = min(range(k), key=totals.__getitem__)
        low = totals[low_color]
        second_color = min((color for color in range(k) if color != low_color), key=totals.__getitem__)
        second = totals[second_color]
    return low
