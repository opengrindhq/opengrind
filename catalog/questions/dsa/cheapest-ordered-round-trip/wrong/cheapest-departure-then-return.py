def cheapest_ordered_round_trip(departure_costs: list[int], return_costs: list[int]) -> int:
    # Wrong on purpose: fixes the cheapest departure that has a later day, then adds the cheapest return after it.
    n = len(departure_costs)
    if n < 2:
        return -1
    i = min(range(n - 1), key=lambda k: departure_costs[k])
    return departure_costs[i] + min(return_costs[i + 1:])
