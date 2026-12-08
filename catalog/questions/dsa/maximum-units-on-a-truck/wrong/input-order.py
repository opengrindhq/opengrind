def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    # Wrong on purpose: takes the types in the order they were given.
    total = 0
    room = truck_size
    for count, units in box_types:
        take = min(count, room)
        total += take * units
        room -= take
    return total
