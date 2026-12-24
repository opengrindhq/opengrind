def min_paint_cost(costs):
    # The least total so far with the current house in each colour.
    red, blue, green = costs[0]
    for i in range(1, len(costs)):
        # Work out all three before replacing any: each one reads the old totals.
        smaller = min(blue, green)
        new_red = costs[i][0] + smaller
        smaller = min(red, green)
        new_blue = costs[i][1] + smaller
        smaller = min(red, blue)
        new_green = costs[i][2] + smaller
        red, blue, green = new_red, new_blue, new_green
    cheapest = min(red, blue, green)
    return cheapest
