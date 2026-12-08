def max_each_row(grid):
    result = []
    for row in grid:
        best = row[0]
        for value in row[1:]:
            if value > best:
                best = value
        result.append(best)
    return result
