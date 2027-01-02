def minimum_operations(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # changes[j][v]: how many cells of column j must change to make it all v.
    changes = [[rows] * 10 for _ in range(cols)]
    for row in grid:
        for col, value in enumerate(row):
            changes[col][value] -= 1

    def fewest_from(j: int, before: int) -> int:
        if j == cols:
            return 0
        fewest = rows * cols
        for v in range(10):
            if v != before:
                fewest = min(fewest, changes[j][v] + fewest_from(j + 1, v))
        return fewest

    return fewest_from(0, -1)
