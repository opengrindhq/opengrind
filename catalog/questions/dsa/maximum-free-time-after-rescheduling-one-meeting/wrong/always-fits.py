def max_free_time(event_time: int, start_time: list[int], end_time: list[int]) -> int:
    # Wrong on purpose: assumes the moved meeting always finds room in another stretch.
    n = len(start_time)
    length = [end_time[i] - start_time[i] for i in range(n)]
    free = [start_time[0]] + [start_time[j] - end_time[j - 1] for j in range(1, n)] + [event_time - end_time[n - 1]]
    best = max(free)
    for i in range(n):
        best = max(best, free[i] + free[i + 1] + length[i])
    return best
