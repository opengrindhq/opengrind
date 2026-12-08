def find_minimum_time(tasks: list[list[int]]) -> int:
    # Wrong on purpose: sort by end, but turn on the earliest free seconds in each window.
    on = [False] * 2002
    total = 0
    for start, end, duration in sorted(tasks, key=lambda task: task[1]):
        running = sum(on[start:end + 1])
        need = duration - running
        t = start
        while need > 0:
            if not on[t]:
                on[t] = True
                total += 1
                need -= 1
            t += 1
    return total
