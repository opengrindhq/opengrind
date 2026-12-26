def min_operations(grid: list[list[int]], x: int) -> int:
    remainder = grid[0][0] % x
    steps = []
    for row in grid:
        for v in row:
            leftover = v % x
            if leftover != remainder:
                return -1  # a move never changes a remainder, so these two cells can't meet
            steps.append(v // x)
    steps.sort()
    middle = len(steps) // 2
    target = steps[middle]
    total = 0
    for s in steps:
        moves = abs(s - target)
        total += moves
    return total
