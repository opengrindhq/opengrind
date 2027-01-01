def check_x_matrix(grid: list[list[int]]) -> bool:
    # Wrong on purpose: the non-zero rule is checked for the top half only.
    n = len(grid)
    half = n // 2
    for i in range(n):
        mirror = n - 1 - i
        for j in range(n):
            on_diagonal = j == i or j == mirror
            if on_diagonal and i < half and grid[i][j] == 0:
                return False
            if not on_diagonal and grid[i][j] != 0:
                return False
    return True
