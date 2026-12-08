def min_total_distance(grid):
    rows = [r for r in range(len(grid)) for c in range(len(grid[0])) if grid[r][c] == 1]
    cols = [c for c in range(len(grid[0])) for r in range(len(grid)) if grid[r][c] == 1]
    total = 0
    for values in (rows, cols):
        median = values[len(values) // 2]
        total += sum(abs(v - median) for v in values)
    return total
