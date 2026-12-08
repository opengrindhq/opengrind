def min_operations(grid: list[list[int]], x: int) -> int:
    values = [v for row in grid for v in row]
    remainder = values[0] % x
    if any(v % x != remainder for v in values):
        return -1
    steps = sorted(v // x for v in values)
    middle = steps[len(steps) // 2]
    return sum(abs(s - middle) for s in steps)
