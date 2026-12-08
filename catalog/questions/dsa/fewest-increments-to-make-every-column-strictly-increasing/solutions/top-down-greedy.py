def minimum_operations(grid: list[list[int]]) -> int:
    total = 0
    for col in range(len(grid[0])):
        below = -1  # the value the next cell has to beat
        for row in grid:
            value = max(row[col], below + 1)
            total += value - row[col]
            below = value
    return total
