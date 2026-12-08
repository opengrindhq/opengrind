def order_of_largest_plus_sign(n: int, mines: list[list[int]]) -> int:
    # Wrong on purpose: the centre cell itself is never checked, so a mine can be the middle of a plus sign.
    grid = [[1] * n for _ in range(n)]
    for r, c in mines:
        grid[r][c] = 0
    best = 0
    for r in range(n):
        for c in range(n):
            m = 0
            while (r - m - 1 >= 0 and r + m + 1 < n and c - m - 1 >= 0 and c + m + 1 < n
                   and grid[r - m - 1][c] and grid[r + m + 1][c]
                   and grid[r][c - m - 1] and grid[r][c + m + 1]):
                m += 1
            best = max(best, m + 1)
    return best
