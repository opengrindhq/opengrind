def distance_between_bus_stops(distance: list[int], start: int, destination: int) -> int:
    total = 0
    stop = start
    while stop != destination:
        total += distance[stop]
        stop = (stop + 1) % len(distance)
    return total
