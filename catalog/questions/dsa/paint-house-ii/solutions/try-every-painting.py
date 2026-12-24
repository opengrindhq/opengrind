def min_paint_cost(costs: list[list[int]]) -> int:
    k = len(costs[0])
    last = len(costs) - 1

    def cheapest_from(house: int, before: int) -> int:
        # The least cost of this house and every one after it, when the house before has color `before`.
        if house == last:
            return min(costs[house][color] for color in range(k) if color != before)
        best = float("inf")
        for color in range(k):
            if color == before:
                continue
            rest = cheapest_from(house + 1, color)
            total = costs[house][color] + rest
            best = min(best, total)
        return best

    answer = cheapest_from(0, -1)  # nothing stands before the first house
    return answer
