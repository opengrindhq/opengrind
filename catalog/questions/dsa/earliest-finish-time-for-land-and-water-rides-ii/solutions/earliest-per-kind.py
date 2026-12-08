def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    land_done = min(s + d for s, d in zip(land_start, land_duration))
    water_done = min(s + d for s, d in zip(water_start, water_duration))
    land_first = min(max(land_done, s) + d for s, d in zip(water_start, water_duration))
    water_first = min(max(water_done, s) + d for s, d in zip(land_start, land_duration))
    return min(land_first, water_first)
