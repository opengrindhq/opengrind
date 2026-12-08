def least_finish_time(tires: list[list[int]], change_time: int, num_laps: int) -> int:
    # A lap after the first of a run that costs more than a change plus the cheapest first lap is never worth running.
    cap = change_time + min(f for f, _ in tires)
    # run[x]: the least time to run x laps in a row on one tire, with no change.
    run = [float("inf")] * (num_laps + 1)
    for f, r in tires:
        lap, total = f, 0
        for x in range(1, num_laps + 1):
            if x > 1 and lap > cap:
                break
            total += lap
            run[x] = min(run[x], total)
            lap *= r
    # best[i]: the least time to finish the first i laps, ending a run exactly there.
    best = [0] + [float("inf")] * num_laps
    for i in range(1, num_laps + 1):
        for x in range(1, i + 1):
            # Every run after the first starts with a change.
            extra = change_time if i > x else 0
            best[i] = min(best[i], best[i - x] + extra + run[x])
    return best[num_laps]
