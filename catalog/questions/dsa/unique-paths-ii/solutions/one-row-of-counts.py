def unique_paths_with_obstacles(obstacle_grid):
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])
    ways = [0] * cols
    for row in range(rows):
        for col in range(cols):
            above = ways[col]  # not yet written this pass: still the row above's count
            if obstacle_grid[row][col] == 1:
                ways[col] = 0  # blocked: wipe the count from above
            elif row == 0 and col == 0:
                ways[col] = 1  # the start: the robot is already here
            elif col > 0:
                left = ways[col - 1]  # already written this pass: this row's count
                ways[col] = above + left
    return ways[cols - 1]
