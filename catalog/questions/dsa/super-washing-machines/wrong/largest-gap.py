def find_min_moves(machines: list[int]) -> int:
    # Wrong on purpose: counts only what crosses each gap, so a machine that must pass both ways looks cheaper than it is.
    n = len(machines)
    total = sum(machines)
    if total % n:
        return -1
    share = total // n
    best = 0
    flow = 0
    for count in machines:
        flow += count - share
        best = max(best, abs(flow))
    return best
