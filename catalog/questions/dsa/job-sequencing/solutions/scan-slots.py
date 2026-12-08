def job_sequencing(jobs: list[list[int]]) -> list[int]:
    n = len(jobs)
    taken = [False] * (n + 1)
    count = 0
    total = 0
    for _, deadline, profit in sorted(jobs, key=lambda job: -job[2]):
        slot = min(deadline, n)
        while slot > 0 and taken[slot]:
            slot -= 1
        if slot > 0:
            taken[slot] = True
            count += 1
            total += profit
    return [count, total]
