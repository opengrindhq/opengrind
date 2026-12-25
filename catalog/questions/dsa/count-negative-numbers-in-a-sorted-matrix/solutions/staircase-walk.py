def count_negatives(grid: list[list[int]]) -> int:
    cols = len(grid[0])
    col = cols - 1
    total = 0
    for row in grid:
        while col >= 0 and row[col] < 0:
            col -= 1
        count = cols - 1 - col  # every cell right of col is negative
        total += count
    return total
