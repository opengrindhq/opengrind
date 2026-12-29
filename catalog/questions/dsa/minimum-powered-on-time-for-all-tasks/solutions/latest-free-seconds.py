def find_minimum_time(tasks: list[list[int]]) -> int:
    by_end = sorted(tasks, key=lambda task: task[1])
    last_second = by_end[-1][1]
    # on[t] is true when the computer is on during second t.
    on = [False] * (last_second + 1)
    total = 0
    for start, end, duration in by_end:
        running = sum(on[start:end + 1])
        need = max(0, duration - running)
        # Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
        added = 0
        t = end
        while added < need:
            if not on[t]:
                on[t] = True
                added += 1
            t -= 1
        total += added
    return total
