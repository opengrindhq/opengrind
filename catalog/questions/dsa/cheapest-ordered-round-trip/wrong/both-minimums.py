def cheapest_ordered_round_trip(departure_costs: list[int], return_costs: list[int]) -> int:
    # Wrong on purpose: ignores that the return must come after the departure.
    if len(departure_costs) < 2:
        return -1
    return min(departure_costs) + min(return_costs)
