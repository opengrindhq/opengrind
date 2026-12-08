def min_cpus(starts, duration):
    order = sorted(starts)
    n = len(order)
    target = order[-1] + duration

    def fits(k):
        finish = []
        for i, s in enumerate(order):
            # With k CPUs, the process at position i waits for the one k places earlier to finish.
            free = finish[i - k] if i >= k else 0
            finish.append(max(s, free) + duration)
        return finish[-1] <= target

    lo, hi = 1, n
    while lo < hi:
        mid = (lo + hi) // 2
        if fits(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
