def min_trips(weights: list[int], k: int) -> int:
    # Wrong on purpose: a load that exactly fills the truck is treated as too full.
    trips = 1
    load = 0
    for w in weights:
        if load + w >= k:
            trips += 1
            load = w
        else:
            load += w
    return trips
