def job_sequencing(jobs: list[list[int]]) -> list[int]:
    # Wrong on purpose: give each job the earliest free slot up to its deadline.
    n = len(jobs)
    slots = [0] * (n + 1)  # the profit of the job in each slot; 0 means free
    count = 0
    total = 0
    ordered = sorted(jobs, key=lambda job: -job[2])
    for _, deadline, profit in ordered:
        for slot in range(1, min(deadline, n) + 1):
            if slots[slot] == 0:
                slots[slot] = profit
                count += 1
                total += profit
                break
    return [count, total]
