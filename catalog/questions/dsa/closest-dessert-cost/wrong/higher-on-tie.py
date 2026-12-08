def closest_cost(base_costs, topping_costs, target):
    # Wrong on purpose: when two totals are equally close, the higher one is kept.
    sums = {0}
    for c in topping_costs:
        sums = {x + j * c for x in sums for j in range(3)}
    return min((b + t for b in base_costs for t in sums), key=lambda total: (abs(total - target), -total))
