def best_single(grid):
    # Most cherries on one right-or-down path, and the cells of that path. NEG when blocked.
    n = len(grid)
    NEG = -10**9
    best = [[NEG] * n for _ in range(n)]
    prev = [[None] * n for _ in range(n)]
    if grid[0][0] == -1:
        return NEG, []
    best[0][0] = grid[0][0]
    for r in range(n):
        for c in range(n):
            if (r, c) == (0, 0) or grid[r][c] == -1:
                continue
            for pr, pc in ((r - 1, c), (r, c - 1)):
                if pr >= 0 and pc >= 0 and best[pr][pc] > NEG and best[pr][pc] + grid[r][c] > best[r][c]:
                    best[r][c] = best[pr][pc] + grid[r][c]
                    prev[r][c] = (pr, pc)
    if best[n - 1][n - 1] == NEG:
        return NEG, []
    cells = []
    cur = (n - 1, n - 1)
    while cur is not None:
        cells.append(cur)
        cur = prev[cur[0]][cur[1]]
    return best[n - 1][n - 1], cells


def cherry_pickup(grid):
    # Wrong on purpose: take the best trip out first, then the best trip back on the cells left over.
    n = len(grid)
    score, cells = best_single(grid)
    if score < 0:
        return 0
    left = [row[:] for row in grid]
    total = 0
    for r, c in cells:
        if left[r][c] == 1:
            total += 1
        left[r][c] = 0
    back, _ = best_single(left)
    return total + max(back, 0)
