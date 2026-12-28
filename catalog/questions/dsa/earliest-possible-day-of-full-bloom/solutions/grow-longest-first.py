def earliest_full_bloom(plant_time: list[int], grow_time: list[int]) -> int:
    order = sorted(range(len(plant_time)), key=lambda i: -grow_time[i])
    day = 0
    best = 0
    for i in order:
        day += plant_time[i]
        bloom = day + grow_time[i]
        best = max(best, bloom)
    return best
