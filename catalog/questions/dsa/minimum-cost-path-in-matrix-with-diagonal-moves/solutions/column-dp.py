def min_path_cost(grid: list[list[int]]) -> int:
    n, m = len(grid), len(grid[0])
    unreached = float('inf')  # no path gets to this cell
    # best[r] is the cheapest cost of a path from the start to row r of the current column.
    best = [unreached] * n
    best[n - 1] = grid[n - 1][0]
    for c in range(1, m):
        before = best  # the costs of the column before
        best = [unreached] * n
        for r in range(n):
            up, down = r - 1, r + 1
            cheapest = before[r]  # the cheapest way to a cell that can move into this one
            if up >= 0:
                cheapest = min(cheapest, before[up])
            if down < n:
                cheapest = min(cheapest, before[down])
            best[r] = cheapest + grid[r][c]
    return best[n - 1]
