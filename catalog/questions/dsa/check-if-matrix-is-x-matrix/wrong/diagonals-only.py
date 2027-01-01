def check_x_matrix(grid: list[list[int]]) -> bool:
    # Wrong on purpose: the cells off the diagonals are never checked.
    n = len(grid)
    for i in range(n):
        mirror = n - 1 - i
        if grid[i][i] == 0 or grid[i][mirror] == 0:
            return False
    return True
