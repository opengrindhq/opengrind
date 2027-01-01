def check_x_matrix(grid: list[list[int]]) -> bool:
    n = len(grid)
    for i in range(n):
        for j in range(n):
            value = grid[i][j]
            on_first = i == j
            on_second = i + j == n - 1
            on_diagonal = on_first or on_second
            if on_diagonal and value == 0:
                return False
            if not on_diagonal and value != 0:
                return False
    return True
