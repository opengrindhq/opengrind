def shift_grid(grid, k):
    m, n = len(grid), len(grid[0])
    for _ in range(k):
        flat = [v for row in grid for v in row]
        flat = [flat[-1]] + flat[:-1]
        grid = [flat[i * n:(i + 1) * n] for i in range(m)]
    return grid
