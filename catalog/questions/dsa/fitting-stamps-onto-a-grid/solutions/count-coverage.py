def possible_to_stamp(grid: list[list[int]], stamp_height: int, stamp_width: int) -> bool:
    m, n = len(grid), len(grid[0])
    # occ[i][j] counts the occupied cells above row i and left of column j, so any rectangle needs four lookups.
    occ = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            above, beside, both = occ[i][j + 1], occ[i + 1][j], occ[i][j]
            total = grid[i][j] + above + beside - both
            occ[i + 1][j + 1] = total
    # A place the stamp fits writes four marks. Summed later, they add 1 inside the stamp and 0 outside it.
    diff = [[0] * (n + 1) for _ in range(m + 1)]
    for top in range(m - stamp_height + 1):
        for left in range(n - stamp_width + 1):
            bottom, right = top + stamp_height, left + stamp_width
            taken = occ[bottom][right] - occ[top][right] - occ[bottom][left] + occ[top][left]
            if taken == 0:
                diff[top][left] += 1
                diff[top][right] -= 1
                diff[bottom][left] -= 1
                diff[bottom][right] += 1
    # cover[r + 1][c + 1] is how many stamps lie over cell (r, c): the sum of the marks above and left of it.
    cover = [[0] * (n + 1) for _ in range(m + 1)]
    for r in range(m):
        for c in range(n):
            above, beside, both = cover[r][c + 1], cover[r + 1][c], cover[r][c]
            count = diff[r][c] + above + beside - both
            cover[r + 1][c + 1] = count
            if grid[r][c] == 0 and count == 0:
                return False
    return True
