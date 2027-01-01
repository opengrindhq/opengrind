def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    land_done = water_done = float("inf")  # the soonest any ride of each kind can end
    for i in range(len(land_start)):
        begin = land_start[i]
        end = begin + land_duration[i]
        land_done = min(land_done, end)
    for j in range(len(water_start)):
        begin = water_start[j]
        end = begin + water_duration[j]
        water_done = min(water_done, end)

    land_first = water_first = float("inf")  # the best finish for each order
    for j in range(len(water_start)):
        begin = max(land_done, water_start[j])
        end = begin + water_duration[j]
        land_first = min(land_first, end)
    for i in range(len(land_start)):
        begin = max(water_done, land_start[i])
        end = begin + land_duration[i]
        water_first = min(water_first, end)
    return min(land_first, water_first)
