def minimum_area(grid: list[list[int]]) -> int:
    rows = [i for i, row in enumerate(grid) if any(row)]
    cols = [j for j in range(len(grid[0])) if any(row[j] for row in grid)]
    return (rows[-1] - rows[0] + 1) * (cols[-1] - cols[0] + 1)
