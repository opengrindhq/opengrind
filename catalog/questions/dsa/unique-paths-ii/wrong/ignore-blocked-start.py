def unique_paths_with_obstacles(obstacle_grid):
    # Wrong on purpose: the start is given one route before its blocked flag is checked.
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])
    ways = [0] * cols
    for row_index in range(rows):
        for col in range(cols):
            if row_index == 0 and col == 0:
                ways[col] = 1
            elif obstacle_grid[row_index][col] == 1:
                ways[col] = 0
            elif col > 0:
                ways[col] += ways[col - 1]
    return ways[cols - 1]
