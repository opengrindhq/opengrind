def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    # Wrong on purpose: prefers the type with the most boxes, not the most units.
    total = 0
    room = truck_size
    for count, units in sorted(box_types, key=lambda box: box[0], reverse=True):
        take = min(count, room)
        total += take * units
        room -= take
    return total
