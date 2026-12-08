def minimum_operations_to_write_y(grid):
    # Wrong on purpose: each group keeps its own most common value, and nothing stops the two from matching.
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
    y_value = max(range(3), key=lambda v: y_counts[v])
    other_value = max(range(3), key=lambda v: other_counts[v])
    return (sum(y_counts) - y_counts[y_value]) + (sum(other_counts) - other_counts[other_value])
