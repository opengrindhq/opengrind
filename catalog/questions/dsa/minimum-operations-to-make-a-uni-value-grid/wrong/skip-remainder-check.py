def min_operations(grid: list[list[int]], x: int) -> int:
    steps = sorted(v // x for row in grid for v in row)
    middle = steps[len(steps) // 2]
    return sum(abs(s - middle) for s in steps)
