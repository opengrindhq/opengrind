def job_sequencing(jobs: list[list[int]]) -> list[int]:
    # Wrong on purpose: take a job whenever fewer jobs are taken than its deadline allows.
    count = 0
    total = 0
    for _, deadline, profit in sorted(jobs, key=lambda job: -job[2]):
        if count < deadline:
            count += 1
            total += profit
    return [count, total]
