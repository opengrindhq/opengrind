from collections import Counter


def least_interval(tasks: list[str], n: int) -> int:
    # Wrong on purpose: rows are n long, so the job's own interval is not counted.
    counts = Counter(tasks)
    most = max(counts.values())
    tied = sum(1 for c in counts.values() if c == most)
    return max(len(tasks), (most - 1) * n + tied)
