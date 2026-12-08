def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    remaining = [list(box) for box in box_types]
    total = 0
    room = truck_size
    while room > 0 and remaining:
        best = max(range(len(remaining)), key=lambda i: remaining[i][1])
        count, units = remaining.pop(best)
        take = min(count, room)
        total += take * units
        room -= take
    return total
