def min_path_cost(grid: list[list[int]], move_cost: list[list[int]]) -> int:
    # Wrong on purpose: each step looks only at the next cell, never at the walk as a whole.
    m, n = len(grid), len(grid[0])
    col = min(range(n), key=lambda j: grid[0][j])
    total = grid[0][col]
    for r in range(1, m):
        value = grid[r - 1][col]
        col = min(range(n), key=lambda j: move_cost[value][j] + grid[r][j])
        total += move_cost[value][col] + grid[r][col]
    return total
