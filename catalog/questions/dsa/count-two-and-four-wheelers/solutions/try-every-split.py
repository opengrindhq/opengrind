def count_vehicles(vehicles: int, wheels: int) -> list[int]:
    # Every try splits the same number of vehicles, with one more four-wheeler each time.
    for four in range(vehicles + 1):
        two = vehicles - four
        counted = 2 * two + 4 * four
        if counted == wheels:
            return [two, four]
    return []
