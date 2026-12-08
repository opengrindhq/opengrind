def car_pooling(trips: list[list[int]], capacity: int) -> bool:
    # change[km] is how many people board at km minus how many get off at km.
    change = [0] * 1002
    for passengers, start, end in trips:
        change[start] += passengers
        change[end] -= passengers
    load = 0
    for km in range(1001):
        load += change[km]
        if load > capacity:
            return False
    return True
