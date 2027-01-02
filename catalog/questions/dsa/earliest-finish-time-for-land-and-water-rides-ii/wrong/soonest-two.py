def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    # Wrong on purpose: takes the ride of each kind that would end soonest on its own, for the second ride as well as the first.
    i = min(range(len(land_start)), key=lambda k: land_start[k] + land_duration[k])
    j = min(range(len(water_start)), key=lambda k: water_start[k] + water_duration[k])
    land_first = max(land_start[i] + land_duration[i], water_start[j]) + water_duration[j]
    water_first = max(water_start[j] + water_duration[j], land_start[i]) + land_duration[i]
    return min(land_first, water_first)
