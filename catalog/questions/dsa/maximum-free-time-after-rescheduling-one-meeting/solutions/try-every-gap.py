def max_free_time(event_time: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    gap_from = [0] + end_time  # gap j opens when meeting j - 1 ends; gap 0 opens with the event
    gap_to = start_time + [event_time]  # gap j closes when meeting j starts; gap n closes with the event
    free = [gap_to[j] - gap_from[j] for j in range(n + 1)]

    best = 0
    for i in range(n):
        after = i + 1  # meeting i stands between gap i and gap after
        length = end_time[i] - start_time[i]
        room, spot = 0, -1  # the longest gap that does not touch meeting i, and its number
        for j in range(n + 1):
            if j != i and j != after and free[j] > room:
                room, spot = free[j], j
        sides = free[i] + free[after]
        opened = sides + length if length <= room else sides
        best = max(best, opened)
    return best
