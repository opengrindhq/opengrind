def entered_cost(costs: list[int], start: int, home: int) -> int:
    # Each line from the start toward the home is entered once. The start line itself is never entered.
    if home > start:
        return sum(costs[start + 1 : home + 1])
    return sum(costs[home:start])


def cheapest_trip_home(start_pos: list[int], home_pos: list[int], row_costs: list[int], col_costs: list[int]) -> int:
    return entered_cost(row_costs, start_pos[0], home_pos[0]) + entered_cost(col_costs, start_pos[1], home_pos[1])
