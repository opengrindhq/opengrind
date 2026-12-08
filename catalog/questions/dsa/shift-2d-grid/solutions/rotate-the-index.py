def shift_grid(grid, k):
    m, n = len(grid), len(grid[0])
    total = m * n
    flat = [v for row in grid for v in row]
    s = k % total
    shifted = [0] * total
    for p in range(total):
        shifted[(p + s) % total] = flat[p]
    return [shifted[i * n:(i + 1) * n] for i in range(m)]
