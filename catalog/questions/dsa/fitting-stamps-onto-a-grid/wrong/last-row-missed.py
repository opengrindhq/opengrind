def possible_to_stamp(grid: list[list[int]], stamp_height: int, stamp_width: int) -> bool:
    # Wrong on purpose: the occupancy check stops one row and one column short, so a stamp may cover an occupied cell on its last row or column.
    m, n = len(grid), len(grid[0])
    h, w = stamp_height, stamp_width
    occ = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            occ[i + 1][j + 1] = occ[i][j + 1] + occ[i + 1][j] - occ[i][j] + grid[i][j]
    diff = [[0] * (n + 1) for _ in range(m + 1)]
    if h <= m and w <= n:
        for i in range(m - h + 1):
            for j in range(n - w + 1):
                if occ[i + h - 1][j + w - 1] - occ[i][j + w - 1] - occ[i + h - 1][j] + occ[i][j] == 0:
                    diff[i][j] += 1
                    diff[i][j + w] -= 1
                    diff[i + h][j] -= 1
                    diff[i + h][j + w] += 1
    cover = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            cover[i + 1][j + 1] = diff[i][j] + cover[i][j + 1] + cover[i + 1][j] - cover[i][j]
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 0 and cover[i + 1][j + 1] == 0:
                return False
    return True
