def find_minimum_time(tasks: list[list[int]]) -> int:
    # on[t] is true when the computer is on during second t.
    on = [False] * 2002
    total = 0
    for start, end, duration in sorted(tasks, key=lambda task: task[1]):
        running = sum(on[start:end + 1])
        need = duration - running
        # Later tasks end no sooner, so the latest seconds are the ones they are most likely to share.
        t = end
        while need > 0:
            if not on[t]:
                on[t] = True
                total += 1
                need -= 1
            t -= 1
    return total
