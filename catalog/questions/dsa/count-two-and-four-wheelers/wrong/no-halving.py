def count_vehicles(vehicles: int, wheels: int) -> list[int]:
    # Wrong on purpose: the extra wheels are used as the four-wheeler count without halving.
    four = wheels - 2 * vehicles
    return [vehicles - four, four]
