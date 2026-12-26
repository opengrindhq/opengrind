def min_operations(grid: list[list[int]], x: int) -> int:
    remainder = grid[0][0] % x
    steps = []
    for row in grid:
        for v in row:
            leftover = v % x
            if leftover != remainder:
                return -1  # a move never changes a remainder, so these two cells can't meet
            steps.append(v // x)
    best = None
    low, high = min(steps), max(steps)
    for target in range(low, high + 1):
        needs = [abs(s - target) for s in steps]
        total = sum(needs)
        if best is None or total < best:
            best = total
    return best
