def count_vehicles(vehicles: int, wheels: int) -> list[int]:
    four = (wheels - 2 * vehicles) // 2
    two = vehicles - four
    return [two, four]
