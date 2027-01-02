LIMIT = 10**9  # more than any answer: 1,000 first laps and 999 switches come to less than 200 million


def least_finish_time(tires: list[list[int]], change_time: int, num_laps: int) -> int:
    # run[x]: the least time to run x laps in a row on one tire, with no switch.
    run = [float("inf")] * (num_laps + 1)
    for f, r in tires:
        lap, total = f, 0
        for x in range(1, num_laps + 1):
            total += lap
            if total > LIMIT:
                break
            run[x] = min(run[x], total)
            lap *= r
    answer = finish(run, change_time, num_laps)
    return answer


# The least time to finish the first `laps` laps, trying every length for the last run.
def finish(run: list[int], change_time: int, laps: int) -> int:
    if laps == 0:
        return 0
    best = float("inf")
    for last in range(1, laps + 1):
        before = laps - last  # laps finished before the last run
        earlier = finish(run, change_time, before)
        # A switch is paid only when something came before the last run.
        extra = change_time if before > 0 else 0
        time = earlier + extra + run[last]
        best = min(best, time)
    return best
