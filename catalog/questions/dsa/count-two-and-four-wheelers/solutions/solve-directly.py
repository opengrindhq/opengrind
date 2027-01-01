def count_vehicles(vehicles: int, wheels: int) -> list[int]:
    extra = wheels - 2 * vehicles
    four = extra // 2
    two = vehicles - four
    return [two, four]
