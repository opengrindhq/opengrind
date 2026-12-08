def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # best[room] is the most value that fits in `room` weight, using the items seen so far.
    best = [0] * (capacity + 1)
    for value, weight in zip(values, weights):
        for room in range(capacity, weight - 1, -1):
            best[room] = max(best[room], best[room - weight] + value)
    return best[capacity]
