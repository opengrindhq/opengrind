def min_cpus(starts, duration):
    order = sorted(starts)
    n = len(order)
    target = order[-1] + duration

    for cpus in range(1, n + 1):
        finish = []
        for i in range(n):
            ready = order[i]
            before = i - cpus  # the process whose CPU frees up first
            free = finish[before] if before >= 0 else 0
            begin = max(ready, free)
            end = begin + duration
            finish.append(end)
            if end > target:
                break  # nobody after this one ends any earlier
        if finish[-1] <= target:
            return cpus
    return n
