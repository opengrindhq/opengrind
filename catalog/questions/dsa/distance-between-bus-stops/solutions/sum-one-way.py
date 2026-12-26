def distance_between_bus_stops(distance: list[int], start: int, destination: int) -> int:
    low, high = min(start, destination), max(start, destination)
    one_way, total = 0, 0
    for i in range(len(distance)):
        total += distance[i]
        if low <= i < high:
            one_way += distance[i]
    other_way = total - one_way
    return min(one_way, other_way)
