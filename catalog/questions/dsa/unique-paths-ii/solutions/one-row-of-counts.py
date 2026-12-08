def unique_paths_with_obstacles(obstacle_grid):
    cols = len(obstacle_grid[0])
    ways = [0] * cols
    for row_index, row in enumerate(obstacle_grid):
        for col in range(cols):
            if row[col] == 1:
                ways[col] = 0
            elif row_index == 0 and col == 0:
                ways[col] = 1
            elif col > 0:
                # ways[col] still holds the count from the row above; ways[col - 1] is already this row's count.
                ways[col] += ways[col - 1]
    return ways[cols - 1]
