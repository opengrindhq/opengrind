def max_each_row(grid):
    # Wrong on purpose: the running largest value starts at 0, so all-negative rows report 0.
    result = []
    for row in grid:
        best = 0
        for value in row:
            if value > best:
                best = value
        result.append(best)
    return result
