def min_sessions(tasks: list[int], session_time: int) -> int:
    n = len(tasks)
    full = (1 << n) - 1
    # best[mask] = (sessions used, hours in the latest one) for the tasks in mask; fewer sessions first.
    best = [None] * (1 << n)
    best[0] = (1, 0)
    for mask in range(full):
        sessions, used = best[mask]
        for j in range(n):
            if (mask >> j) & 1:
                continue
            filled = used + tasks[j]  # the latest session if task j joins it
            state = (sessions, filled) if filled <= session_time else (sessions + 1, tasks[j])
            target = mask | (1 << j)
            old = best[target]
            best[target] = kept = state if old is None or state < old else old
    return best[full][0]
