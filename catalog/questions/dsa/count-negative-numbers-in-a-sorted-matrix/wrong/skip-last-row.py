def count_negatives(grid: list[list[int]]) -> int:
    total = 0
    for row in grid[:-1]:
        for value in row:
            if value < 0:
                total += 1
    return total
