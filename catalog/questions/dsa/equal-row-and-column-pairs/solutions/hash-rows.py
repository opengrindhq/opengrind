from collections import Counter


def equal_pairs(grid: list[list[int]]) -> int:
    n = len(grid)
    # Each row, as a tuple, is a key; rows_with[key] counts the rows holding that key.
    rows_with = Counter(tuple(row) for row in grid)
    count = 0
    for c in range(n):
        column = tuple(grid[k][c] for k in range(n))
        count += rows_with[column]
    return count
