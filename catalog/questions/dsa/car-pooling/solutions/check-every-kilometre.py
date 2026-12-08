def car_pooling(trips: list[list[int]], capacity: int) -> bool:
    # The road is at most 1000 kilometres, so checking each one is fast enough at the limits.
    for km in range(1001):
        load = sum(p for p, start, end in trips if start <= km < end)
        if load > capacity:
            return False
    return True
