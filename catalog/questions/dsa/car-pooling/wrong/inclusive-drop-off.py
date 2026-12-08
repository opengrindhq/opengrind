def car_pooling(trips: list[list[int]], capacity: int) -> bool:
    # Wrong on purpose: the drop-off kilometre still counts the people who are getting off.
    for km in range(1001):
        load = sum(p for p, start, end in trips if start <= km <= end)
        if load > capacity:
            return False
    return True
