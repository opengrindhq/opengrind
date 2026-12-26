def cheapest_ordered_round_trip(departure_costs: list[int], return_costs: list[int]) -> int:
    n = len(departure_costs)
    if n < 2:
        return -1
    cheapest_departure = departure_costs[0]
    best = cheapest_departure + return_costs[1]
    for j in range(1, n):
        total = cheapest_departure + return_costs[j]
        best = min(best, total)
        # Only now may day j be a departure, for later returns.
        cheapest_departure = min(cheapest_departure, departure_costs[j])
    return best
