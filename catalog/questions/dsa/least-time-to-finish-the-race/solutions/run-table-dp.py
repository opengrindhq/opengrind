def least_finish_time(tires: list[list[int]], change_time: int, num_laps: int) -> int:
    # After a run's first lap, a lap that costs more than a switch plus the cheapest first lap is never worth running.
    cheapest = min(f for f, _ in tires)
    cap = change_time + cheapest
    # run[x]: the least time to run x laps in a row on one tire, with no switch.
    run = [float("inf")] * (num_laps + 1)
    for f, r in tires:
        lap, total = f, 0
        for x in range(1, num_laps + 1):
            if x > 1:
                lap *= r
                if lap > cap:
                    break
            total += lap
            run[x] = min(run[x], total)
    # best[i]: the least time to finish the first i laps.
    best = [0] + [float("inf")] * num_laps
    for i in range(1, num_laps + 1):
        for last in range(1, i + 1):
            before = i - last  # laps finished before the last run
            # Every run after the first starts with a switch.
            extra = change_time if before > 0 else 0
            time = best[before] + extra + run[last]
            best[i] = min(best[i], time)
    return best[num_laps]
