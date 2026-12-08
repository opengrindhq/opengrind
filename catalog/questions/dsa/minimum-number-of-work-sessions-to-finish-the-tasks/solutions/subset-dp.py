def min_sessions(tasks: list[int], session_time: int) -> int:
    n = len(tasks)
    full = (1 << n) - 1
    # best[mask] = (sessions used, hours in the latest one) for the tasks in mask; fewer sessions first.
    best = [None] * (1 << n)
    best[0] = (1, 0)
    for mask in range(1 << n):
        state = best[mask]
        if state is None:
            continue
        sessions, used = state
        for j in range(n):
            if (mask >> j) & 1:
                continue
            if used + tasks[j] <= session_time:
                nxt = (sessions, used + tasks[j])
            else:
                nxt = (sessions + 1, tasks[j])
            target = mask | (1 << j)
            if best[target] is None or nxt < best[target]:
                best[target] = nxt
    return best[full][0]
