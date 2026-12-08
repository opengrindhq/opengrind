def completion_times(starts: list[int], durations: list[int]) -> list[int]:
    # Wrong on purpose: sorts by arrival but ignores idle time, so each task starts right after the last one ends.
    order = sorted(range(len(starts)), key=lambda i: starts[i])
    finish = [0] * len(starts)
    total = 0
    for i in order:
        total += durations[i]
        finish[i] = total
    return finish
