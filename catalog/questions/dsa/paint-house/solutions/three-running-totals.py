def min_paint_cost(costs):
    # Cheapest total so far for the current house in each colour.
    red, blue, green = costs[0]
    for r, b, g in costs[1:]:
        red, blue, green = r + min(blue, green), b + min(red, green), g + min(red, blue)
    return min(red, blue, green)
