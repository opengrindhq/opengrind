from collections import Counter


def least_interval(tasks: list[str], n: int) -> int:
    counts = Counter(tasks)
    most = max(counts.values())
    # Every job of the busiest letter but its last starts a full row: the job, then n intervals of waiting.
    rows = most - 1
    width = n + 1
    # Letters that tie for the most jobs all need an interval in the last row.
    tied = 0
    for letter, count in counts.items():
        if count == most:
            tied += 1
    frame = rows * width + tied
    # The other letters fill the waits. If they don't all fit, the rows grow and nothing is idle.
    intervals = max(len(tasks), frame)
    return intervals
