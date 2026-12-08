def max_value(values: list[int], weights: list[int], capacity: int) -> int:
    best = [0] * (capacity + 1)
    for room in range(1, capacity + 1):
        # Anything that fits in a smaller bag still fits in this one.
        best[room] = best[room - 1]
        for value, weight in zip(values, weights):
            if weight <= room:
                best[room] = max(best[room], best[room - weight] + value)
    return best[capacity]
