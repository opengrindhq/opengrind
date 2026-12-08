def shift_grid(grid, k):
    # Wrong on purpose: reduces k by the row length instead of the cell count.
    m, n = len(grid), len(grid[0])
    flat = [v for row in grid for v in row]
    k %= n
    shifted = [flat[(p - k) % (m * n)] for p in range(m * n)]
    return [shifted[i * n:(i + 1) * n] for i in range(m)]
