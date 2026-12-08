from collections import Counter


def least_interval(tasks: list[str], n: int) -> int:
    # Wrong on purpose: counts only one letter for the last row, however many tie for the most jobs.
    most = max(Counter(tasks).values())
    return max(len(tasks), (most - 1) * (n + 1) + 1)
