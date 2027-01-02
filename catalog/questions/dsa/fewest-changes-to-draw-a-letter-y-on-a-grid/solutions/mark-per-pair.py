def minimum_operations_to_write_y(grid):
    n = len(grid)
    mid = n // 2
    on_y = [[(r <= mid and c in (r, n - 1 - r)) or (c == mid and r >= mid) for c in range(n)] for r in range(n)]
    best = None
    for y_value in range(3):
        for other_value in range(3):
            if y_value == other_value:
                continue
            # Every cell that does not hold the value its group must have.
            to_change = [
                [r, c]
                for r in range(n)
                for c in range(n)
                if grid[r][c] != (y_value if on_y[r][c] else other_value)
            ]
            cost = len(to_change)
            if best is None or cost < best:
                best = cost
    return best
