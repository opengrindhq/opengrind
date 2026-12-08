def equal_pairs(grid: list[list[int]]) -> int:
    # Wrong on purpose: only row i is compared with column i, so the other pairs are never looked at.
    n = len(grid)
    return sum(1 for i in range(n) if grid[i] == [grid[k][i] for k in range(n)])
