def max_free_time(event_time: int, k: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    free_from = [0] + end_time  # gap i opens when meeting i - 1 ends; gap 0 opens with the event
    free_to = start_time + [event_time]  # gap i closes when meeting i starts; gap n closes with the event
    gaps = [free_to[i] - free_from[i] for i in range(n + 1)]

    best = 0
    for first in range(n - k + 1):
        last = first + k  # moving the k meetings between gaps first and last joins those gaps
        total = sum(gaps[first : last + 1])
        best = max(best, total)
    return best
