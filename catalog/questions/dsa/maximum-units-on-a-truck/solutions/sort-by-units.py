def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    # Every box takes the same room, so the types with the most units per box go first.
    total = 0
    room = truck_size
    for count, units in sorted(box_types, key=lambda box: box[1], reverse=True):
        take = min(count, room)
        total += take * units
        room -= take
        if room == 0:
            break
    return total
