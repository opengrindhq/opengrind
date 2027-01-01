def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    # Wrong on purpose: only ever takes the land ride first.
    land_done = min(s + d for s, d in zip(land_start, land_duration))
    return min(max(land_done, s) + d for s, d in zip(water_start, water_duration))
