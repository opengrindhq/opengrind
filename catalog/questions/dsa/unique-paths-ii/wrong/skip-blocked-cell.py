def unique_paths_with_obstacles(obstacle_grid):
    # Wrong on purpose: a blocked cell is skipped instead of set to zero, so the count from the row above leaks through.
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])
    ways = [0] * cols
    for row_index in range(rows):
        for col in range(cols):
            if obstacle_grid[row_index][col] == 1:
                if row_index == 0 and col == 0:
                    ways[col] = 0
                continue
            if row_index == 0 and col == 0:
                ways[col] = 1
            elif col > 0:
                ways[col] += ways[col - 1]
    return ways[cols - 1]
