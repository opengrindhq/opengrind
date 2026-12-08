def order_of_largest_plus_sign(n: int, mines: list[list[int]]) -> int:
    # Wrong on purpose: the arm going right is never counted, so a mine on that side is ignored.
    grid = [[1] * n for _ in range(n)]
    for r, c in mines:
        grid[r][c] = 0
    up = [[0] * n for _ in range(n)]
    left = [[0] * n for _ in range(n)]
    down = [[0] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if grid[r][c]:
                up[r][c] = (up[r - 1][c] if r > 0 else 0) + 1
                left[r][c] = (left[r][c - 1] if c > 0 else 0) + 1
    for r in range(n - 1, -1, -1):
        for c in range(n - 1, -1, -1):
            if grid[r][c]:
                down[r][c] = (down[r + 1][c] if r < n - 1 else 0) + 1
    best = 0
    for r in range(n):
        for c in range(n):
            best = max(best, min(up[r][c], down[r][c], left[r][c]))
    return best
