def closest_cost(base_costs, topping_costs, target):
    # Wrong on purpose: each topping is taken at most once, so the second helping is never counted.
    sums = {0}
    for c in topping_costs:
        sums = sums | {x + c for x in sums}
    return min((b + t for b in base_costs for t in sums), key=lambda total: (abs(total - target), total))
