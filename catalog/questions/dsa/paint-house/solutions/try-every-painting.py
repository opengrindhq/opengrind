COLOURS = ["red", "blue", "green"]


def min_paint_cost(costs):
    last = len(costs) - 1

    def cheapest_from(house, before):
        # The least cost of this house and every one after it, when the house before has colour `before`.
        best = float("inf")
        for colour in range(3):
            if colour == before:
                continue
            choice, cost = COLOURS[colour], costs[house][colour]  # the name is only for reading along
            rest = cheapest_from(house + 1, colour) if house < last else 0
            best = min(best, cost + rest)
        return best

    answer = cheapest_from(0, -1)  # nothing stands before the first house
    return answer
