def check_x_matrix(grid: list[list[int]]) -> bool:
    n = len(grid)
    # marked holds 1 where the X needs a non-zero value, and 0 where it needs a zero.
    marked = [[0] * n for _ in range(n)]
    for i in range(n):
        mirror = n - 1 - i
        marked[i][i] = 1
        marked[i][mirror] = 1
    for i in range(n):
        for j in range(n):
            filled = 1 if grid[i][j] != 0 else 0
            wanted = marked[i][j]
            if filled != wanted:
                return False
    return True
