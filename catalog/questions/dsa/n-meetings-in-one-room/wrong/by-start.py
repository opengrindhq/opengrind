def max_meetings(starts: list[int], ends: list[int]) -> int:
    # Wrong on purpose: takes meetings in order of their start time.
    order = sorted(range(len(starts)), key=lambda i: starts[i])
    count = 0
    last_end = -1
    for i in order:
        if starts[i] > last_end:
            count += 1
            last_end = ends[i]
    return count
