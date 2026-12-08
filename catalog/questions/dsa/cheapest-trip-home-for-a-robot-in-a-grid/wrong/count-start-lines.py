def cheapest_trip_home(start_pos: list[int], home_pos: list[int], row_costs: list[int], col_costs: list[int]) -> int:
    # Wrong on purpose: charges the start row and start column too, which the robot never enters.
    def inclusive(costs: list[int], a: int, b: int) -> int:
        return sum(costs[min(a, b) : max(a, b) + 1])

    return inclusive(row_costs, start_pos[0], home_pos[0]) + inclusive(col_costs, start_pos[1], home_pos[1])
