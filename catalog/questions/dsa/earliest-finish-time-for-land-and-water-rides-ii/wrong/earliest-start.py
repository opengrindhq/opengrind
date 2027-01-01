def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    # Wrong on purpose: the first ride is the one that opens first, however long it takes.
    a = min(range(len(land_start)), key=lambda i: land_start[i])
    b = min(range(len(water_start)), key=lambda j: water_start[j])
    land_done = land_start[a] + land_duration[a]
    water_done = water_start[b] + water_duration[b]
    land_first = min(max(land_done, s) + d for s, d in zip(water_start, water_duration))
    water_first = min(max(water_done, s) + d for s, d in zip(land_start, land_duration))
    return min(land_first, water_first)
