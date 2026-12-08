def min_trips(weights: list[int], k: int) -> int:
    trips = 1
    load = 0
    for w in weights:
        if load + w > k:
            trips += 1
            load = w
        else:
            load += w
    return trips
