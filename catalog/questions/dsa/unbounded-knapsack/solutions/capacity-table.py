def max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # best[room] is the most value a bag with that much room can hold.
    best = [0] * (capacity + 1)
    for room in range(1, capacity + 1):
        # Anything that fits in a smaller bag still fits in this one.
        most = best[room - 1]
        for value, weight in zip(values, weights):
            if weight <= room:
                left = room - weight
                total = best[left] + value
                most = max(most, total)
        best[room] = most
    return best[capacity]
