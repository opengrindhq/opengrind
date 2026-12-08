def distance_between_bus_stops(distance: list[int], start: int, destination: int) -> int:
    low, high = min(start, destination), max(start, destination)
    one_way = sum(distance[low:high])
    return min(one_way, sum(distance) - one_way)
