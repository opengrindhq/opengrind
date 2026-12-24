def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    # Wrong on purpose: prefers the type with the most boxes, not the most units.
    ordered = sorted(box_types, key=lambda box: box[0], reverse=True)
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
