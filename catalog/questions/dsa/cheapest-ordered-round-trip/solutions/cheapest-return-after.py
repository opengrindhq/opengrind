def cheapest_ordered_round_trip(departure_costs: list[int], return_costs: list[int]) -> int:
    n = len(departure_costs)
    if n < 2:
        return -1
    cheapest_return = return_costs[n - 1]
    best = departure_costs[n - 2] + cheapest_return
    for i in range(n - 2, -1, -1):
        total = departure_costs[i] + cheapest_return
        best = min(best, total)
        # Only now may day i be a return, for earlier departures.
        cheapest_return = min(cheapest_return, return_costs[i])
    return best
