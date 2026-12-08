def num_enclaves(grid: list[list[int]]) -> int:
    # Wrong on purpose: counts every land cell away from the edge, without checking whether a walk can reach the edge.
    m, n = len(grid), len(grid[0])
    return sum(grid[i][j] for i in range(1, m - 1) for j in range(1, n - 1))
