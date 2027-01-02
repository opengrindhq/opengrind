def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    best = float("inf")
    for i in range(len(land_start)):
        land_end = land_start[i] + land_duration[i]
        for j in range(len(water_start)):
            water_end = water_start[j] + water_duration[j]
            water_begin = max(land_end, water_start[j])
            land_first = water_begin + water_duration[j]
            land_begin = max(water_end, land_start[i])
            water_first = land_begin + land_duration[i]
            best = min(best, land_first, water_first)
    return best
