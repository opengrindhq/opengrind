def max_each_row(grid):
    result = []
    for i in range(len(grid)):
        row = grid[i]
        best = row[0]  # a number from this row, never 0
        for j in range(1, len(row)):
            value = row[j]
            if value > best:
                best = value
        result.append(best)
    return result
