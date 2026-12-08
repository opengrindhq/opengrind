def distance_between_bus_stops(distance: list[int], start: int, destination: int) -> int:
    one_way = sum(distance[start:destination])
    return min(one_way, sum(distance) - one_way)
