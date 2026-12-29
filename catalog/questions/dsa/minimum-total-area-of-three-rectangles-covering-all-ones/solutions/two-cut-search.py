from itertools import accumulate


def minimum_sum(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # rowp[r][c]: ones in row r left of column c; colp[c][r]: ones in column c above row r
    rowp = [[0, *accumulate(row)] for row in grid]
    colp = [[0, *accumulate(column)] for column in zip(*grid)]

    def box(r1: int, r2: int, c1: int, c2: int) -> int:
        # Area of the smallest rectangle holding every 1 in rows r1..r2-1 and columns c1..c2-1; 0 if none.
        hit_rows = [r for r in range(r1, r2) if rowp[r][c2] > rowp[r][c1]]
        hit_cols = [c for c in range(c1, c2) if colp[c][r2] > colp[c][r1]]
        return (hit_rows[-1] - hit_rows[0] + 1) * (hit_cols[-1] - hit_cols[0] + 1) if hit_rows else 0

    # Any configuration costs at most three whole-grid boxes, so this start is never too small.
    best = 3 * rows * cols
    # Both cuts run the same way: three strips.
    for a in range(1, rows):
        for b in range(a + 1, rows):
            first = box(0, a, 0, cols)
            second = box(a, b, 0, cols)
            third = box(b, rows, 0, cols)
            row_strips = first + second + third
            best = min(best, row_strips)
    for i in range(1, cols):
        for j in range(i + 1, cols):
            left_part = box(0, rows, 0, i)
            mid_part = box(0, rows, i, j)
            right_part = box(0, rows, j, cols)
            column_strips = left_part + mid_part + right_part
            best = min(best, column_strips)
    # One straight cut, and one side of it cut again the other way: a whole side and two quarters.
    for r in range(1, rows):
        top, bottom = box(0, r, 0, cols), box(r, rows, 0, cols)
        for c in range(1, cols):
            top_left, top_right = box(0, r, 0, c), box(0, r, c, cols)
            bottom_left, bottom_right = box(r, rows, 0, c), box(r, rows, c, cols)
            left, right = box(0, rows, 0, c), box(0, rows, c, cols)
            keep_top = top + bottom_left + bottom_right
            keep_bottom = bottom + top_left + top_right
            keep_left = left + top_right + bottom_right
            keep_right = right + top_left + bottom_left
            best = min(best, keep_top, keep_bottom, keep_left, keep_right)
    return best
