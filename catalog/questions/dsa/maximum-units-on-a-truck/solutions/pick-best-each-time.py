def maximum_units(box_types: list[list[int]], truck_size: int) -> int:
    unused = list(range(len(box_types)))
    total = 0
    loaded = 0
    while unused and loaded < truck_size:
        best = max(unused, key=lambda i: box_types[i][1])
        unused.remove(best)
        count, units = box_types[best]
        room = truck_size - loaded
        take = min(count, room)
        gain = take * units
        total += gain
        loaded += take
    return total
