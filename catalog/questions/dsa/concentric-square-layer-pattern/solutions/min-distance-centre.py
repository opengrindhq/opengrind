def magical_pattern(n: int) -> list[list[int]]:
    size = 2 * n - 1
    mid = n - 1
    grid = []
    for i in range(size):
        row_dist = abs(i - mid)
        row = []
        for j in range(size):
            col_dist = abs(j - mid)
            row.append(min(row_dist, col_dist) + 1)
        grid.append(row)
    return grid
