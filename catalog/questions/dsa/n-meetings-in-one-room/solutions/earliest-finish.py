def max_meetings(starts: list[int], ends: list[int]) -> int:
    order = sorted(range(len(starts)), key=lambda i: ends[i])
    count = 0
    last_end = -1
    for i in order:
        # Every meeting taken so far ends by last_end, so one comparison is enough.
        if starts[i] > last_end:
            count += 1
            last_end = ends[i]
    return count
