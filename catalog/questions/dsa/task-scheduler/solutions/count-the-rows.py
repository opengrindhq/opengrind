from collections import Counter


def least_interval(tasks: list[str], n: int) -> int:
    counts = Counter(tasks)
    most = max(counts.values())
    # Letters that tie for the most jobs all need an interval in the last row.
    tied = sum(1 for c in counts.values() if c == most)
    # Each full row is one job followed by n waiting intervals; the other letters fill those gaps.
    return max(len(tasks), (most - 1) * (n + 1) + tied)
