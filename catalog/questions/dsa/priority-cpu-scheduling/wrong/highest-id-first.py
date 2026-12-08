def priority_schedule(burst: list[int], priority: list[int]) -> list[list[int]]:
    # Wrong on purpose: reverse=True also flips the tie-break, so the later position runs first.
    n = len(burst)
    order = sorted(range(n), key=lambda i: (priority[i], i), reverse=True)
    waiting = [0] * n
    turnaround = [0] * n
    elapsed = 0
    for i in order:
        waiting[i] = elapsed
        elapsed += burst[i]
        turnaround[i] = elapsed
    return [waiting, turnaround]
