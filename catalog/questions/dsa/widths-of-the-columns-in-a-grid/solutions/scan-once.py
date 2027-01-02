def find_column_width(grid: list[list[int]]) -> list[int]:
    widths = [0] * len(grid[0])
    for row in grid:
        for c, value in enumerate(row):
            count = len(str(value))
            widths[c] = max(widths[c], count)
    return widths
