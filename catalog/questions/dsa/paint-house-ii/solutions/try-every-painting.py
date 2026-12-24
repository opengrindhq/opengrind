def min_paint_cost(costs: list[list[int]]) -> int:
    k = len(costs[0])
    last = len(costs) - 1

    def cheapest_from(house: int, before: int) -> int:
        # The least cost of this house and every one after it, when the house before has color `before`.
        answer = min(
            costs[house][color] + (cheapest_from(house + 1, color) if house < last else 0)
            for color in range(k)
            if color != before
        )
        return answer

    return cheapest_from(0, -1)  # nothing stands before the first house
