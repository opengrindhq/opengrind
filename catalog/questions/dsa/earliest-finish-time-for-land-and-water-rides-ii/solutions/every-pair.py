def earliest_finish(land_start: list[int], land_duration: list[int], water_start: list[int], water_duration: list[int]) -> int:
    best = 10 ** 18
    for ls, ld in zip(land_start, land_duration):
        for ws, wd in zip(water_start, water_duration):
            land_first = max(ls + ld, ws) + wd
            water_first = max(ws + wd, ls) + ld
            best = min(best, land_first, water_first)
    return best
