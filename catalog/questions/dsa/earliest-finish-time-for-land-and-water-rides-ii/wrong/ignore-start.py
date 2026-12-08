def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    # Wrong on purpose: the second ride is assumed to start as soon as the first one ends, ignoring its own start time.
    land_done = min(s + d for s, d in zip(land_start, land_duration))
    water_done = min(s + d for s, d in zip(water_start, water_duration))
    return min(land_done + min(water_duration), water_done + min(land_duration))
