def order_of_largest_plus_sign(n: int, mines: list[list[int]]) -> int:
    grid = [[1] * n for _ in range(n)]
    for mine_row, mine_col in mines:
        grid[mine_row][mine_col] = 0
    # Consecutive ones ending at each cell in each direction, the cell itself included.
    up = [[0] * n for _ in range(n)]
    left = [[0] * n for _ in range(n)]
    down = [[0] * n for _ in range(n)]
    right = [[0] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if grid[r][c]:
                up[r][c] = (up[r - 1][c] if r > 0 else 0) + 1
                left[r][c] = (left[r][c - 1] if c > 0 else 0) + 1
    for i in range(n - 1, -1, -1):
        for j in range(n - 1, -1, -1):
            if grid[i][j]:
                down[i][j] = (down[i + 1][j] if i < n - 1 else 0) + 1
                right[i][j] = (right[i][j + 1] if j < n - 1 else 0) + 1
    # A plus sign is as big as its shortest arm lets it be.
    order = [[0] * n for _ in range(n)]
    best = 0
    for row in range(n):
        for col in range(n):
            order[row][col] = min(up[row][col], down[row][col], left[row][col], right[row][col])
            best = max(best, order[row][col])
    return best
