def odd_cells(m: int, n: int, indices: list[list[int]]) -> int:
    grid = [[0] * n for _ in range(m)]
    for r, c in indices:
        for j in range(n):
            grid[r][j] += 1
        for i in range(m):
            grid[i][c] += 1
    odd = 0
    for row in grid:
        for value in row:
            odd += value % 2
    return odd
