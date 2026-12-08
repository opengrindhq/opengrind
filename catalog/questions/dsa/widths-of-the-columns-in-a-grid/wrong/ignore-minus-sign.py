def find_column_width(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: measures the absolute value, so the minus sign is never counted.
    widths = [0] * len(grid[0])
    for row in grid:
        for c, value in enumerate(row):
            widths[c] = max(widths[c], len(str(abs(value))))
    return widths
