def assign_jobs(partners, jobs):
    hours = 24
    none = len(partners)
    # best[s][e]: lowest index of a partner who starts at or before s and ends at or after e.
    best = [[none] * (hours + 2) for _ in range(hours + 1)]
    for i, (start, end) in enumerate(partners):
        best[start][end] = min(best[start][end], i)
    for s in range(hours + 1):
        for e in range(hours, -1, -1):
            if s > 0:
                best[s][e] = min(best[s][e], best[s - 1][e])
            best[s][e] = min(best[s][e], best[s][e + 1])
    return [best[s][e] if best[s][e] < none else -1 for s, e in jobs]
