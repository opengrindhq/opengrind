def count_negatives(grid: list[list[int]]) -> int:
    cols = len(grid[0])
    total = 0
    for row in grid:
        count = 0  # negatives in this row
        for col in range(cols):
            if row[col] < 0:
                count += 1
        total += count
    return total
