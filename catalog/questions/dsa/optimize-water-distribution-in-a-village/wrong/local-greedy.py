# Wrong on purpose: each house takes the cheaper of its own well and its cheapest pipe, one house at a time.
def min_cost_to_supply_water(wells, pipes):
    cheapest = [float("inf")] * (len(wells) + 1)
    for a, b, cost in pipes:
        cheapest[a] = min(cheapest[a], cost)
        cheapest[b] = min(cheapest[b], cost)
    total = 0
    for house, well in enumerate(wells, 1):
        pipe = cheapest[house]
        pay = min(well, pipe)
        total += pay
    return total
