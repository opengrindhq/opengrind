def unique_paths_with_obstacles(obstacle_grid):
    rows, cols = len(obstacle_grid), len(obstacle_grid[0])

    def routes(row, col):
        # How many routes run from this cell to the finish.
        if row == rows or col == cols or obstacle_grid[row][col] == 1:
            return 0  # off the grid, or blocked
        if row == rows - 1 and col == cols - 1:
            return 1  # the finish: one route, which stops here
        move = "down"
        below = routes(row + 1, col)
        move = "right"
        beside = routes(row, col + 1)
        return below + beside

    answer = routes(0, 0)  # the start's count is every route
    return answer
