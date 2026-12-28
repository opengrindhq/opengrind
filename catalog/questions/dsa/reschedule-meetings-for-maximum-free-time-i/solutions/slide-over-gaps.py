def max_free_time(event_time: int, k: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    free_from = [0] + end_time  # gap i opens when meeting i - 1 ends; gap 0 opens with the event
    free_to = start_time + [event_time]  # gap i closes when meeting i starts; gap n closes with the event
    gaps = []
    for i in range(n + 1):
        gaps.append(free_to[i] - free_from[i])

    first_total = sum(gaps[: k + 1])
    window = first_total
    best = first_total
    for right in range(k + 1, n + 1):
        out = right - k - 1
        entering = gaps[right]
        leaving = gaps[out]
        window += entering - leaving
        best = max(best, window)
    return best
