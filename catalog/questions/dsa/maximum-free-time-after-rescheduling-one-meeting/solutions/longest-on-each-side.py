def max_free_time(event_time: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    gap_from = [0] + end_time  # gap j opens when meeting j - 1 ends; gap 0 opens with the event
    gap_to = start_time + [event_time]  # gap j closes when meeting j starts; gap n closes with the event
    free = [gap_to[j] - gap_from[j] for j in range(n + 1)]

    # right[k]: the longest gap to the right of meeting k, leaving out the one that touches it
    right = [0] * n
    for k in range(n - 2, -1, -1):
        touching, enters = k + 1, k + 2  # gap touching is beside meeting k, so gap enters is the first that counts
        right[k] = max(right[touching], free[enters])

    best = 0
    left = 0  # the longest gap to the left of meeting i, leaving out the one that touches it
    for i in range(n):
        after = i + 1  # meeting i stands between gap i and gap after
        length = end_time[i] - start_time[i]
        room = max(left, right[i])
        sides = free[i] + free[after]
        opened = sides + length if length <= room else sides
        best = max(best, opened)
        left = max(left, free[i])
    return best
