def car_pooling(trips: list[list[int]], capacity: int) -> bool:
    # The road ends at the farthest drop-off.
    last = max(end for _, _, end in trips)
    # change[km] is how many people board at km minus how many get off at km.
    change = [0] * (last + 1)
    for passengers, start, end in trips:
        change[start] += passengers
        change[end] -= passengers
    load = 0
    for km in range(last + 1):
        load += change[km]
        if load > capacity:
            return False
    return True
