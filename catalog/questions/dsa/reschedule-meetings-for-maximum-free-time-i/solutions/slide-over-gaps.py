def max_free_time(event_time: int, k: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    # gaps[i] is the free time just before meeting i; the last gap runs from the final meeting to the end.
    gaps = [start_time[0]] + [start_time[i] - end_time[i - 1] for i in range(1, n)] + [event_time - end_time[-1]]
    window = sum(gaps[: k + 1])
    best = window
    for i in range(k + 1, n + 1):
        window += gaps[i] - gaps[i - k - 1]
        best = max(best, window)
    return best
