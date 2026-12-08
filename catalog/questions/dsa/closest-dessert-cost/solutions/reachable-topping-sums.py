def closest_cost(base_costs, topping_costs, target):
    # The closest single base is d away from target. A topping total that takes the dessert
    # past target + d is strictly worse than that base, so the table stops there.
    d = min(abs(b - target) for b in base_costs)
    cap = target + d
    sums = {0}
    for c in topping_costs:
        sums = {x + j * c for x in sums for j in range(3) if x + j * c <= cap}
    # Closest to target first; on a tie, the lower total.
    return min((b + t for b in base_costs for t in sums), key=lambda total: (abs(total - target), total))
