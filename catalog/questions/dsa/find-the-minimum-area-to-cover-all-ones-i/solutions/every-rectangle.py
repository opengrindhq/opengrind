def minimum_area(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    total = sum(row.count(1) for row in grid)
    best = m * n  # the whole grid always holds every 1
    for top in range(m):
        for bottom in range(top, m):
            for left in range(n):
                for right in range(left, n):
                    height = bottom - top + 1
                    width = right - left + 1
                    area = height * width
                    inside = 0
                    for i in range(top, bottom + 1):
                        for j in range(left, right + 1):
                            if grid[i][j] == 1:
                                inside += 1
                    if inside == total:
                        best = min(best, area)
    return best
