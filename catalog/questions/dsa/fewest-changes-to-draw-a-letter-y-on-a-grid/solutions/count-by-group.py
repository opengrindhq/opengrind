def minimum_operations_to_write_y(grid):
    n = len(grid)
    mid = n // 2
    y_counts = [0, 0, 0]
    other_counts = [0, 0, 0]
    for r in range(n):
        for c in range(n):
            on_y = (r <= mid and c in (r, n - 1 - r)) or (c == mid and r >= mid)
            if on_y:
                y_counts[grid[r][c]] += 1
            else:
                other_counts[grid[r][c]] += 1
    y_total = sum(y_counts)
    other_total = sum(other_counts)
    best = None
    for y_value in range(3):
        for other_value in range(3):
            if y_value == other_value:
                continue
            y_changes = y_total - y_counts[y_value]
            other_changes = other_total - other_counts[other_value]
            cost = y_changes + other_changes
            if best is None or cost < best:
                best = cost
    return best
