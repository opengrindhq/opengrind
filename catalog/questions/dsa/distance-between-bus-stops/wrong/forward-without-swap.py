def distance_between_bus_stops(distance: list[int], start: int, destination: int) -> int:
    one_way, total = 0, 0
    for i in range(len(distance)):
        total += distance[i]
        if start <= i < destination:
            one_way += distance[i]
    other_way = total - one_way
    return min(one_way, other_way)
