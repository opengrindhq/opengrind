def minimum_area(grid: list[list[int]]) -> int:
    # Wrong on purpose: the width comes only from the columns of a one in the first or last row.
    rows = [i for i, row in enumerate(grid) if any(row)]
    top, bottom = rows[0], rows[-1]
    cols = [j for j in range(len(grid[0])) if grid[top][j] == 1 or grid[bottom][j] == 1]
    return (bottom - top + 1) * (max(cols) - min(cols) + 1)
