import heapq


def get_order(tasks: list[list[int]]) -> list[int]:
    n = len(tasks)
    by_release = sorted(range(n), key=lambda i: tasks[i][0])
    ready = []  # min-heap of (duration, number)
    result = []
    clock = 0
    pos = 0
    while pos < n or ready:
        # Nobody is waiting: jump to the next release.
        if not ready and tasks[by_release[pos]][0] > clock:
            clock = tasks[by_release[pos]][0]
        while pos < n and tasks[by_release[pos]][0] <= clock:
            i = by_release[pos]
            heapq.heappush(ready, (tasks[i][1], i))
            pos += 1
        duration, task = heapq.heappop(ready)
        result.append(task)
        start = clock
        clock = start + duration
    return result
