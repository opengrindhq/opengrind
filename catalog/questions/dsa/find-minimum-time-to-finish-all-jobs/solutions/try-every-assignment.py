def minimum_time_required(jobs: list[int], k: int) -> int:
    loads = [0] * k
    best = sum(jobs)
    n = len(jobs)

    def place(i: int) -> None:
        nonlocal best
        if i == n:
            best = min(best, max(loads))
            return
        for w in range(k):
            loads[w] += jobs[i]
            place(i + 1)
            loads[w] -= jobs[i]

    place(0)
    return best
