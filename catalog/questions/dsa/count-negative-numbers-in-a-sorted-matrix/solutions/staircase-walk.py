def count_negatives(grid: list[list[int]]) -> int:
    cols = len(grid[0])
    col = cols - 1
    total = 0
    for row in grid:
        while col >= 0 and row[col] < 0:
            col -= 1
        total += cols - 1 - col
    return total
