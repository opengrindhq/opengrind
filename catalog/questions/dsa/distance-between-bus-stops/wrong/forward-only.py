def distance_between_bus_stops(distance: list[int], start: int, destination: int) -> int:
    one_way = 0
    stop = start
    while stop != destination:
        road = distance[stop]
        one_way += road
        stop = (stop + 1) % len(distance)
    return one_way
