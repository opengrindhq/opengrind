def unique_paths_with_obstacles(obstacle_grid):
    # Wrong on purpose: every free top-row cell starts with one route, even one past a wall.
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])
    ways = [1 if obstacle_grid[0][col] == 0 else 0 for col in range(cols)]
    for row in range(1, rows):
        if obstacle_grid[row][0] == 1:
            ways[0] = 0
        for col in range(1, cols):
            if obstacle_grid[row][col] == 1:
                ways[col] = 0
            else:
                ways[col] += ways[col - 1]
    return ways[cols - 1]
