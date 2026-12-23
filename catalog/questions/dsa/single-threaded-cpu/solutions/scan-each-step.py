def get_order(tasks: list[list[int]]) -> list[int]:
    pending = set(range(len(tasks)))
    result = []
    clock = 0
    while pending:
        ready = [i for i in pending if tasks[i][0] <= clock]
        if not ready:
            # Nobody is waiting: jump to the next release.
            clock = min(tasks[i][0] for i in pending)
            continue
        best = min(ready, key=lambda i: (tasks[i][1], i))
        pending.remove(best)
        result.append(best)
        clock += tasks[best][1]
    return result
