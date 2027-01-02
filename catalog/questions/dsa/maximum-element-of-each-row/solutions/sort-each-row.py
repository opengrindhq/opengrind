def max_each_row(grid):
    result = []
    for i in range(len(grid)):
        ordered = sorted(grid[i])  # a sorted copy: the input stays as it was
        best = ordered[-1]
        result.append(best)
    return result
