def min_path_cost(grid: list[list[int]]) -> int:
    n, m = len(grid), len(grid[0])
    # best[r] is the cheapest cost to stand on row r in the column being filled.
    best = [float('inf')] * n
    best[n - 1] = grid[n - 1][0]
    for c in range(1, m):
        nxt = [float('inf')] * n
        for r in range(n):
            cheapest = min(best[pr] for pr in (r - 1, r, r + 1) if 0 <= pr < n)
            nxt[r] = cheapest + grid[r][c]
        best = nxt
    return best[n - 1]
