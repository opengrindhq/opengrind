def earliest_full_bloom(plant_time: list[int], grow_time: list[int]) -> int:
    # Wrong on purpose: the seeds that take longest to plant go first.
    order = sorted(range(len(plant_time)), key=lambda i: -plant_time[i])
    day = 0
    best = 0
    for i in order:
        day += plant_time[i]
        bloom = day + grow_time[i]
        best = max(best, bloom)
    return best
