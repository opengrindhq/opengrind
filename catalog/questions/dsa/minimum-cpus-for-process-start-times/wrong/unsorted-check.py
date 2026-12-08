def min_cpus(starts, duration):
    # Wrong on purpose: the check never sorts the ready times.
    order = starts
    n = len(order)
    target = max(starts) + duration

    def fits(k):
        finish = []
        for i, s in enumerate(order):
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
