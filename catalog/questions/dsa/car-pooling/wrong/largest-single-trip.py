def car_pooling(trips: list[list[int]], capacity: int) -> bool:
    # Wrong on purpose: each trip is checked alone, so trips riding at the same time are never added up.
    return all(passengers <= capacity for passengers, _, _ in trips)
