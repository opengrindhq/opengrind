def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # Wrong on purpose: the room loop goes upward, so an item can be counted again after it is added.
    best = [0] * (capacity + 1)
    for value, weight in zip(values, weights):
        for room in range(weight, capacity + 1):
            left = room - weight
            leave = best[room]
            take = value + best[left]
            best[room] = max(leave, take)
    return best[capacity]
