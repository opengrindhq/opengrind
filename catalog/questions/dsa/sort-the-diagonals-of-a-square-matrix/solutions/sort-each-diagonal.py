def sort_matrix(grid: list[list[int]]) -> list[list[int]]:
    n = len(grid)
    result = [line[:] for line in grid]
    # Diagonal d holds the cells where column minus row is d.
    for d in range(-(n - 1), n):
        # It starts in the first column when d is negative, and in the first row otherwise.
        row, col = max(0, -d), max(0, d)
        r, c = row, col
        cells, values = [], []
        while r < n and c < n:
            cells.append((r, c))
            values.append(grid[r][c])
            r += 1
            c += 1
        # On or below the main diagonal (d <= 0) the largest comes first; above it the smallest does.
        ordered = sorted(values, reverse=d <= 0)
        for (y, x), value in zip(cells, ordered):
            result[y][x] = value
    return result
