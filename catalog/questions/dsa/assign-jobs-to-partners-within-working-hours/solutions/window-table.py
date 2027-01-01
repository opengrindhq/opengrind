def assign_jobs(partners, jobs):
    hours = 24
    none = len(partners)  # larger than every partner number, so any partner beats it
    # best[s][e]: the lowest-numbered partner who covers a job from s to e.
    best = [[none] * (hours + 2) for _ in range(hours + 1)]
    first = hours  # the hour the earliest partner starts
    for i, (start, end) in enumerate(partners):
        if i < best[start][end]:
            best[start][end] = i
        first = min(first, start)
    for s in range(first, hours + 1):  # nobody covers a job that starts before first
        for e in range(hours, s, -1):  # a job ends after it starts
            above = best[s - 1][e] if s > 0 else none  # covers the job that starts an hour earlier
            if above < best[s][e]:
                best[s][e] = above
            right = best[s][e + 1]  # covers the job that ends an hour later
            if right < best[s][e]:
                best[s][e] = right
    result = []
    for s, e in jobs:
        found = best[s][e]
        result.append(found if found < none else -1)
    return result
