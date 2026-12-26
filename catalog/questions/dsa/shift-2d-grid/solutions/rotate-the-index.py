def shift_grid(grid, k):
    m, n = len(grid), len(grid[0])
    total = m * n
    s = k % total

    flat = []
    for row in grid:
        for value in row:
            flat.append(value)

    shifted = [None] * total
    for p in range(total):
        target = p + s
        place = target % total
        shifted[place] = flat[p]

    return [shifted[i * n:(i + 1) * n] for i in range(m)]
