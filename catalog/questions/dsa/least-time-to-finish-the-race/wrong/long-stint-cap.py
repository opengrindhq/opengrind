def least_finish_time(tires: list[list[int]], change_time: int, num_laps: int) -> int:
    # Wrong on purpose: a run on one tire is assumed to stop after ten laps, whatever the change time.
    run = [float("inf")] * (num_laps + 1)
    for f, r in tires:
        lap, total = f, 0
        for x in range(1, min(num_laps, 10) + 1):
            total += lap
            run[x] = min(run[x], total)
            lap *= r
    best = [0] + [float("inf")] * num_laps
    for i in range(1, num_laps + 1):
        for x in range(1, i + 1):
            extra = change_time if i > x else 0
            best[i] = min(best[i], best[i - x] + extra + run[x])
    return best[num_laps]
