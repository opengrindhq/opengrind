def max_free_time(event_time: int, start_time: list[int], end_time: list[int]) -> int:
    n = len(start_time)
    length = [end_time[i] - start_time[i] for i in range(n)]
    # free[j]: the free time before meeting j. free[n] is the free time after the last meeting.
    free = [start_time[0]] + [start_time[j] - end_time[j - 1] for j in range(1, n)] + [event_time - end_time[n - 1]]
    best = max(free)
    by_size = sorted(range(n + 1), key=lambda j: -free[j])
    for i in range(n):
        # Meeting i sits between free[i] and free[i + 1]. Moved to the far side of that space, it leaves them joined.
        sides = free[i] + free[i + 1]
        best = max(best, sides)
        merged = sides + length[i]
        # The two largest gaps that are not beside meeting i.
        beside = [i, i + 1]
        others = []
        for j in by_size:
            if j not in beside:
                others.append(j)
                if len(others) == 2:
                    break
        top = free[others[0]] if others else 0
        if top < length[i]:
            continue
        second = free[others[1]] if len(others) == 2 else 0
        if second >= length[i]:
            # Meeting i can land in the second gap, which keeps the top gap whole.
            best = max(best, merged, top)
        else:
            # Only the top gap fits, and it shrinks by the meeting's length.
            best = max(best, merged, second, top - length[i])
    return best
