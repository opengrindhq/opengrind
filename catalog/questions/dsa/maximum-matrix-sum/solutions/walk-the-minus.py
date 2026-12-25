def max_matrix_sum(matrix):
    n = len(matrix)
    grid = [list(row) for row in matrix]
    # One path through every cell: along a row, down, and back along the next. Each cell touches the next one.
    path = []
    for i in range(n):
        for j in range(n):
            path.append((i, j if i % 2 == 0 else n - 1 - j))

    # Walk the path and push every minus sign ahead of us. Two that meet cancel out.
    r, c = path[0]
    for next_r, next_c in path[1:]:
        here = grid[r][c]
        ahead = grid[next_r][next_c]
        if here < 0:
            grid[r][c] = -here
            grid[next_r][next_c] = -ahead
        r, c = next_r, next_c

    total = sum(sum(row) for row in grid)
    if grid[r][c] >= 0:
        return total

    # One minus sign is left, on the last cell. Carry it back over every cell, and write down the total on each.
    totals = [[None] * n for _ in range(n)]
    totals[r][c] = total
    best = total
    for k in range(len(path) - 1, 0, -1):
        from_r, from_c = path[k]
        to_r, to_c = path[k - 1]
        here = grid[from_r][from_c]
        ahead = grid[to_r][to_c]
        grid[from_r][from_c] = -here
        grid[to_r][to_c] = -ahead
        total -= 2 * (here + ahead)
        totals[to_r][to_c] = total
        best = max(best, total)
    return best
