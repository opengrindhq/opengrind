import heapq


def get_order(tasks: list[list[int]]) -> list[int]:
    # Wrong on purpose: on equal durations the higher task number is picked first.
    n = len(tasks)
    by_release = sorted(range(n), key=lambda i: tasks[i][0])
    ready = []
    result = []
    clock = 0
    pos = 0
    while pos < n or ready:
        if not ready and tasks[by_release[pos]][0] > clock:
            clock = tasks[by_release[pos]][0]
        while pos < n and tasks[by_release[pos]][0] <= clock:
            i = by_release[pos]
            heapq.heappush(ready, (tasks[i][1], -i))
            pos += 1
        duration, neg = heapq.heappop(ready)
        result.append(-neg)
        clock += duration
    return result
