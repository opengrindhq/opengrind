def minimum_operations(grid: list[list[int]]) -> int:
    total = 0
    for col in range(len(grid[0])):
        above = -1  # what the cell above ended at; -1 lets the top cell stay
        for row in range(len(grid)):
            value = grid[row][col]
            ended = max(value, above + 1)
            added = ended - value
            total += added
            above = ended
    return total
