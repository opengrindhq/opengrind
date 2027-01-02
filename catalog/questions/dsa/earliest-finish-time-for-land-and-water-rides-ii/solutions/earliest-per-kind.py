def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    land_done = water_done = float("inf")  # the soonest any ride of each kind can end
    for i in range(len(land_start)):
        land_open = land_start[i]
        land_end = land_open + land_duration[i]
        land_done = min(land_done, land_end)
    for j in range(len(water_start)):
        water_open = water_start[j]
        water_end = water_open + water_duration[j]
        water_done = min(water_done, water_end)

    land_first = water_first = float("inf")  # the best finish for each order
    for j in range(len(water_start)):
        water_begin = max(land_done, water_start[j])
        water_finish = water_begin + water_duration[j]
        land_first = min(land_first, water_finish)
    for i in range(len(land_start)):
        land_begin = max(water_done, land_start[i])
        land_finish = land_begin + land_duration[i]
        water_first = min(water_first, land_finish)
    return min(land_first, water_first)
