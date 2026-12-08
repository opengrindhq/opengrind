def minimum_sum(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # rowp[r][c]: ones in row r left of column c; colp[c][r]: ones in column c above row r
    rowp = [[0] * (cols + 1) for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            rowp[r][c + 1] = rowp[r][c] + grid[r][c]
    colp = [[0] * (rows + 1) for _ in range(cols)]
    for c in range(cols):
        for r in range(rows):
            colp[c][r + 1] = colp[c][r] + grid[r][c]

    def box(r1: int, r2: int, c1: int, c2: int) -> int:
        # Area of the smallest rectangle holding every 1 in rows r1..r2-1 and columns c1..c2-1; 0 if none.
        hit_rows = [r for r in range(r1, r2) if rowp[r][c2] - rowp[r][c1] > 0]
        if not hit_rows:
            return 0
        hit_cols = [c for c in range(c1, c2) if colp[c][r2] - colp[c][r1] > 0]
        return (hit_rows[-1] - hit_rows[0] + 1) * (hit_cols[-1] - hit_cols[0] + 1)

    # Any configuration costs at most three whole-grid boxes, so this start is never too small.
    best = 3 * rows * cols
    # Three strips, all cut the same way.
    for a in range(1, rows):
        for b in range(a + 1, rows):
            best = min(best, box(0, a, 0, cols) + box(a, b, 0, cols) + box(b, rows, 0, cols))
    for a in range(1, cols):
        for b in range(a + 1, cols):
            best = min(best, box(0, rows, 0, a) + box(0, rows, a, b) + box(0, rows, b, cols))
    # One straight cut, and one side of it cut again the other way.
    for r in range(1, rows):
        for c in range(1, cols):
            best = min(
                best,
                box(0, r, 0, cols) + box(r, rows, 0, c) + box(r, rows, c, cols),
                box(r, rows, 0, cols) + box(0, r, 0, c) + box(0, r, c, cols),
                box(0, rows, 0, c) + box(0, r, c, cols) + box(r, rows, c, cols),
                box(0, rows, c, cols) + box(0, r, 0, c) + box(r, rows, 0, c),
            )
    return best
