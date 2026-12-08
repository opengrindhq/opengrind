def max_free_time(event_time: int, k: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    gaps = [start_time[0]] + [start_time[i] - end_time[i - 1] for i in range(1, n)] + [event_time - end_time[-1]]
    return max(sum(gaps[i : i + k + 1]) for i in range(n - k + 1))
