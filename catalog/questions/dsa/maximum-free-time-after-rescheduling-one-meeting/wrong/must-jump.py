def max_free_time(event_time: int, start_time: list[int], end_time: list[int]) -> int:
    # Wrong on purpose: skips a meeting that fits in no other gap, and forgets that it can still slide.
    n = len(start_time)
    free = [start_time[0]] + [start_time[j] - end_time[j - 1] for j in range(1, n)] + [event_time - end_time[n - 1]]
    best = max(free)
    for i in range(n):
        length = end_time[i] - start_time[i]
        if any(free[j] >= length for j in range(n + 1) if j != i and j != i + 1):
            best = max(best, free[i] + free[i + 1] + length)
    return best
