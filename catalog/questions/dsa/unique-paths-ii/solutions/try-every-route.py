def unique_paths_with_obstacles(obstacle_grid):
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])

    def routes_from(row, col):
        if row == rows or col == cols or obstacle_grid[row][col] == 1:
            return 0
        if row == rows - 1 and col == cols - 1:
            return 1
        return routes_from(row + 1, col) + routes_from(row, col + 1)

    return routes_from(0, 0)
