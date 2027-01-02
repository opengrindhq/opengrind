def max_free_time(event_time: int, start_time: list[int], end_time: list[int]) -> int:
    # Wrong on purpose: looks for room in the longest gap of all, even when that gap touches the meeting.
    n = len(start_time)
    free = [start_time[0]] + [start_time[j] - end_time[j - 1] for j in range(1, n)] + [event_time - end_time[n - 1]]
    longest = max(free)
    best = 0
    for i in range(n):
        length = end_time[i] - start_time[i]
        sides = free[i] + free[i + 1]
        best = max(best, sides + length if length <= longest else sides)
    return best
