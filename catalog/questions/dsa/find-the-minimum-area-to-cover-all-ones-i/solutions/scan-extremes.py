def minimum_area(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    top, bottom, left, right = m, -1, n, -1
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1:
                top = min(top, i)
                bottom = max(bottom, i)
                left = min(left, j)
                right = max(right, j)
                height = bottom - top + 1
                width = right - left + 1
                area = height * width  # the smallest rectangle around the ones so far
    return area
