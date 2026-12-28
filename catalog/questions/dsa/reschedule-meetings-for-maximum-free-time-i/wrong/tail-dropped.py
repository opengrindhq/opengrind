def max_free_time(event_time: int, k: int, start_time: list[int], end_time: list[int]) -> int:
    # Wrong on purpose: the free time after the last meeting never enters the window.
    n = len(start_time)
    free_from = [0] + end_time
    gaps = []
    for i in range(n):
        gaps.append(start_time[i] - free_from[i])

    window = sum(gaps[: k + 1])
    best = window
    for right in range(k + 1, n):
        window += gaps[right] - gaps[right - k - 1]
        best = max(best, window)
    return best
