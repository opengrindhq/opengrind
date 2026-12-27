def minimum_time_required(jobs: list[int], k: int) -> int:
    jobs = sorted(jobs, reverse=True)
    n = len(jobs)
    total = sum(jobs)
    share = -(-total // k)  # an equal share of all the work, rounded up
    lower = max(jobs[0], share)  # no split can finish sooner than this
    loads = [0] * k
    best = total  # one worker doing every job

    def place(i: int, busiest: int) -> None:
        nonlocal best
        if busiest >= best:
            return
        if i == n:
            best = busiest
            return
        tried = set()
        for w in range(k):
            load = loads[w]
            # Workers with the same total are interchangeable, so one try is enough.
            if load in tried:
                continue
            tried.add(load)
            new_load = load + jobs[i]
            if new_load >= best:
                continue
            loads[w] = new_load
            place(i + 1, max(busiest, new_load))
            loads[w] = load
            if best == lower:
                return

    place(0, 0)
    return best
