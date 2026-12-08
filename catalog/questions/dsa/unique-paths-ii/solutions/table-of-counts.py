def unique_paths_with_obstacles(obstacle_grid):
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])
    ways = [[0] * cols for _ in range(rows)]
    for row in range(rows):
        for col in range(cols):
            if obstacle_grid[row][col] == 1:
                continue
            if row == 0 and col == 0:
                ways[row][col] = 1
                continue
            from_above = ways[row - 1][col] if row > 0 else 0
            from_left = ways[row][col - 1] if col > 0 else 0
            ways[row][col] = from_above + from_left
    return ways[rows - 1][cols - 1]
