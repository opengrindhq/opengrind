def job_sequencing(jobs: list[list[int]]) -> list[int]:
    # Wrong on purpose: give each job the earliest free slot up to its deadline.
    n = len(jobs)
    taken = [False] * (n + 1)
    count = 0
    total = 0
    for _, deadline, profit in sorted(jobs, key=lambda job: -job[2]):
        for slot in range(1, min(deadline, n) + 1):
            if not taken[slot]:
                taken[slot] = True
                count += 1
                total += profit
                break
    return [count, total]
