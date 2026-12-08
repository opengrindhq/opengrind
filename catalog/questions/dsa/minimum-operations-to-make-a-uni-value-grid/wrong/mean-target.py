def min_operations(grid: list[list[int]], x: int) -> int:
    values = [v for row in grid for v in row]
    remainder = values[0] % x
    if any(v % x != remainder for v in values):
        return -1
    steps = [v // x for v in values]
    target = sum(steps) // len(steps)
    return sum(abs(s - target) for s in steps)
