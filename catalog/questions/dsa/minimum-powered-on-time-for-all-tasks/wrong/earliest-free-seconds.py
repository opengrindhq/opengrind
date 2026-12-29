def find_minimum_time(tasks: list[list[int]]) -> int:
    # Wrong on purpose: sort by end, but turn on the earliest free seconds in each window.
    by_end = sorted(tasks, key=lambda task: task[1])
    last_second = by_end[-1][1]
    on = [False] * (last_second + 1)
    total = 0
    for start, end, duration in by_end:
        running = sum(on[start:end + 1])
        need = max(0, duration - running)
        added = 0
        t = start
        while added < need:
            if not on[t]:
                on[t] = True
                added += 1
            t += 1
        total += added
    return total
