def job_sequencing(jobs: list[list[int]]) -> list[int]:
    n = len(jobs)
    # parent[s] is s while slot s is free. A taken slot points to an earlier slot, and every slot between is taken.
    # Slot 0 stands for "no slot".
    parent = list(range(n + 1))

    def find(s: int) -> int:
        while parent[s] != s:
            parent[s] = parent[parent[s]]  # skip ahead, and leave a shortcut
            s = parent[s]
        return s

    count = 0
    total = 0
    ordered = sorted(jobs, key=lambda job: -job[2])
    for _, deadline, profit in ordered:
        slot = find(min(deadline, n))
        if slot > 0:
            parent[slot] = slot - 1  # taken: searches go on from the slot before
            count += 1
            total += profit
    return [count, total]
