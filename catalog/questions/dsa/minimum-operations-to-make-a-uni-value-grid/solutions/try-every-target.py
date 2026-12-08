def min_operations(grid: list[list[int]], x: int) -> int:
    values = [v for row in grid for v in row]
    remainder = values[0] % x
    if any(v % x != remainder for v in values):
        return -1
    steps = [v // x for v in values]
    best = None
    for target in range(min(steps), max(steps) + 1):
        cost = sum(abs(s - target) for s in steps)
        if best is None or cost < best:
            best = cost
    return best
