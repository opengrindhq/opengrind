def equal_pairs(grid: list[list[int]]) -> int:
    n = len(grid)
    # Each row, as a tuple, is a key; row_counts[key] counts the rows holding that key.
    row_counts = {}
    for row in grid:
        key = tuple(row)
        row_counts[key] = row_counts.get(key, 0) + 1
    count = 0
    for c in range(n):
        column = tuple(grid[k][c] for k in range(n))
        found = row_counts.get(column, 0)  # the rows equal to this column
        count += found
    return count
