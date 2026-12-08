def sort_matrix(grid: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the main diagonal is treated as part of the top-right triangle.
    n = len(grid)
    result = [row[:] for row in grid]
    for d in range(-(n - 1), n):
        r, c = max(0, -d), max(0, d)
        cells = []
        while r < n and c < n:
            cells.append((r, c))
            r += 1
            c += 1
        values = sorted((grid[y][x] for y, x in cells), reverse=d < 0)
        for (y, x), v in zip(cells, values):
            result[y][x] = v
    return result
