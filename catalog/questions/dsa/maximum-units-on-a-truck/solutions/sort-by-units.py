def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    # Every box takes the same room, so the types with the most units per box go first.
    ordered = sorted(box_types, key=lambda box: box[1], reverse=True)
    total = 0
    loaded = 0
    for count, units in ordered:
        room = truck_size - loaded
        take = min(count, room)
        gain = take * units
        total += gain
        loaded += take
        if loaded == truck_size:
            break
    return total
