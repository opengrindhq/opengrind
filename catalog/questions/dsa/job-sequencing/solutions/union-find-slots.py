def job_sequencing(jobs: list[list[int]]) -> list[int]:
    n = len(jobs)
    # parent[s] points to the latest free slot at or before s; 0 means no slot is left.
    parent = list(range(n + 1))

    def find(s: int) -> int:
        while parent[s] != s:
            parent[s] = parent[parent[s]]
            s = parent[s]
        return s

    count = 0
    total = 0
    for _, deadline, profit in sorted(jobs, key=lambda job: -job[2]):
        slot = find(min(deadline, n))
        if slot > 0:
            parent[slot] = slot - 1
            count += 1
            total += profit
    return [count, total]
