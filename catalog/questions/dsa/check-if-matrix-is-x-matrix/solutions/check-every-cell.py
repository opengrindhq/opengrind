def check_x_matrix(grid: list[list[int]]) -> bool:
    n = len(grid)
    for i in range(n):
        for j in range(n):
            on_diagonal = i == j or i + j == n - 1
            if on_diagonal and grid[i][j] == 0:
                return False
            if not on_diagonal and grid[i][j] != 0:
                return False
    return True
