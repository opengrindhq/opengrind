def job_sequencing(jobs: list[list[int]]) -> list[int]:
    n = len(jobs)
    # slots[s] holds the profit of the job in slot s; 0 means the slot is free. Slot 0 stands for "no slot".
    slots = [0] * (n + 1)
    count = 0
    total = 0
    ordered = sorted(jobs, key=lambda job: -job[2])
    for _, deadline, profit in ordered:
        slot = min(deadline, n)
        while slot > 0 and slots[slot] > 0:
            slot -= 1
        if slot > 0:
            slots[slot] = profit
            count += 1
            total += profit
    return [count, total]
