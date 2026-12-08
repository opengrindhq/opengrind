def max_free_time(event_time: int, k: int, start_time: list[int], end_time: list[int]) -> int:
    # Wrong on purpose: the free time after the last meeting never enters the window.
    n = len(start_time)
    gaps = [start_time[0]] + [start_time[i] - end_time[i - 1] for i in range(1, n)]
    window = sum(gaps[: k + 1])
    best = window
    for i in range(k + 1, n):
        window += gaps[i] - gaps[i - k - 1]
        best = max(best, window)
    return best
