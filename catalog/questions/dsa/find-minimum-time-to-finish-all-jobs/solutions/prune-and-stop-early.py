def minimum_time_required(jobs: list[int], k: int) -> int:
    jobs = sorted(jobs, reverse=True)
    n = len(jobs)
    loads = [0] * k
    best = [sum(jobs)]
    lower = max(jobs[0], -(-sum(jobs) // k))

    def place(i: int, busiest: int) -> None:
        if busiest >= best[0]:
            return
        if i == n:
            best[0] = busiest
            return
        tried = set()
        for w in range(k):
            # Workers with the same total are interchangeable, so one try is enough.
            if loads[w] in tried:
                continue
            tried.add(loads[w])
            new_load = loads[w] + jobs[i]
            if new_load >= best[0]:
                continue
            loads[w] = new_load
            place(i + 1, max(busiest, new_load))
            loads[w] -= jobs[i]
            if best[0] == lower:
                return

    place(0, 0)
    return best[0]
