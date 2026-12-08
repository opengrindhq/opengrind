def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # Wrong on purpose: the room loop goes upward, so an item can be counted again after it is added.
    best = [0] * (capacity + 1)
    for value, weight in zip(values, weights):
        for room in range(weight, capacity + 1):
            best[room] = max(best[room], best[room - weight] + value)
    return best[capacity]
