def max_points(grid, queries):
    values = [value for row in grid for value in row]
    return [sum(1 for value in values if value < limit) if grid[0][0] < limit else 0 for limit in queries]
