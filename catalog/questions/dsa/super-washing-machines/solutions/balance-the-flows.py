def find_min_moves(machines: list[int]) -> int:
    n = len(machines)
    total = sum(machines)
    if total % n:
        return -1
    average = total // n
    best = 0
    flow = 0
    for count in machines:
        surplus = count - average
        # Net dresses that must cross the gap to the right of this machine; negative means leftward.
        flow += surplus
        best = max(best, abs(flow), surplus)
    return best
