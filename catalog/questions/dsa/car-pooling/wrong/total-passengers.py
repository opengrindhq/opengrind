def car_pooling(trips: list[list[int]], capacity: int) -> bool:
    # Wrong on purpose: seats are counted once per trip, as if nobody ever got off.
    return sum(passengers for passengers, _, _ in trips) <= capacity
