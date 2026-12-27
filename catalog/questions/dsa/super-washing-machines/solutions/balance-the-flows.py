def find_min_moves(machines: list[int]) -> int:
    n = len(machines)
    total = sum(machines)
    if total % n:
        return -1
    share = total // n
    best = 0
    flow = 0
    for count in machines:
        surplus = count - share  # what this machine must lose; negative when it needs dresses
        # Net dresses that must cross the gap to the right of this machine; negative means leftward.
        flow += surplus
        crossing = abs(flow)
        best = max(best, crossing, surplus)
    return best
