def find_min_moves(machines: list[int]) -> int:
    # Wrong on purpose: the answer is the biggest single surplus, ignoring dresses that cross several gaps.
    n = len(machines)
    total = sum(machines)
    if total % n:
        return -1
    average = total // n
    return max(m - average for m in machines)
