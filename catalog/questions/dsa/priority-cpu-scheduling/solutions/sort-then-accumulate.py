def priority_schedule(burst: list[int], priority: list[int]) -> list[list[int]]:
    n = len(burst)
    # Highest priority first; equal priorities keep the lower position first.
    order = sorted(range(n), key=lambda i: (-priority[i], i))
    waiting = [0] * n
    turnaround = [0] * n
    elapsed = 0
    for i in order:
        waiting[i] = elapsed
        elapsed += burst[i]
        turnaround[i] = elapsed
    return [waiting, turnaround]
