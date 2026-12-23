def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # best[room] is the most value that fits in `room` weight, using the items seen so far.
    best = [0] * (capacity + 1)
    for value, weight in zip(values, weights):
        # Going down keeps each item to a single use.
        for room in range(capacity, weight - 1, -1):
            left = room - weight
            leave = best[room]
            take = value + best[left]
            best[room] = max(leave, take)
    return best[capacity]
