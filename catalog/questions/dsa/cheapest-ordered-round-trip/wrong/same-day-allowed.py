def cheapest_ordered_round_trip(departure_costs: list[int], return_costs: list[int]) -> int:
    # Wrong on purpose: compares today's departure before adding today's return.
    n = len(departure_costs)
    if n < 2:
        return -1
    cheapest_departure = departure_costs[0]
    best = cheapest_departure + return_costs[1]
    for j in range(1, n):
        cheapest_departure = min(cheapest_departure, departure_costs[j])
        total = cheapest_departure + return_costs[j]
        best = min(best, total)
    return best
