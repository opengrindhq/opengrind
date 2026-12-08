def min_path_cost(grid: list[list[int]], move_cost: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # cost[c] is the cheapest total of a walk that ends on column c of the current row.
    cost = grid[0][:]
    for r in range(1, m):
        cost = [
            min(cost[i] + move_cost[grid[r - 1][i]][j] for i in range(n)) + grid[r][j]
            for j in range(n)
        ]
    return min(cost)
