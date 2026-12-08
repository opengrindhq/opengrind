def check_x_matrix(grid: list[list[int]]) -> bool:
    # Wrong on purpose: the non-zero rule is checked for the top half only.
    n = len(grid)
    for i in range(n):
        for j in range(n):
            on_diagonal = i == j or i + j == n - 1
            if on_diagonal and i < n // 2 and grid[i][j] == 0:
                return False
            if not on_diagonal and grid[i][j] != 0:
                return False
    return True
