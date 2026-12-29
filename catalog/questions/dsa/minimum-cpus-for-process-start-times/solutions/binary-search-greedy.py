def finish_times(order, cpus, duration):
    finish = []
    for i in range(len(order)):
        ready = order[i]
        before = i - cpus  # the process whose CPU frees up first
        free = finish[before] if before >= 0 else 0
        begin = max(ready, free)
        finish.append(begin + duration)
    return finish


def min_cpus(starts, duration):
    order = sorted(starts)
    n = len(order)
    target = order[-1] + duration

    lo, hi = 1, n  # with n CPUs nobody waits
    while lo < hi:
        mid = (lo + hi) // 2
        finish = finish_times(order, mid, duration)
        last = finish[-1]  # the last in line is the last to finish
        if last <= target:
            hi = mid  # more CPUs work too; mid may still be the fewest
        else:
            lo = mid + 1  # fewer CPUs fail too
    return lo
