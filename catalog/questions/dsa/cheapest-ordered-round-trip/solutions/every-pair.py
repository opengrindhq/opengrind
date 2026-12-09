def cheapest_ordered_round_trip(departure_costs: list[int], return_costs: list[int]) -> int:
    n = len(departure_costs)
    if n < 2:
        return -1
    best = None
    for i in range(n):
        for j in range(i + 1, n):
            total = departure_costs[i] + return_costs[j]
            if best is None or total < best:
                best = total
    return best
