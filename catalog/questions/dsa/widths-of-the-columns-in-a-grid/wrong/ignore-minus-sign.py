def find_column_width(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: counts the characters of the absolute value, so the minus sign is left out.
    widths = [0] * len(grid[0])
    for row in grid:
        for c, value in enumerate(row):
            count = len(str(abs(value)))
            widths[c] = max(widths[c], count)
    return widths
