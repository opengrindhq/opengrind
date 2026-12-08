def min_path_cost(grid: list[list[int]]) -> int:
    # Wrong on purpose: the down-right move is never used.
    n, m = len(grid), len(grid[0])
    best = [float('inf')] * n
    best[n - 1] = grid[n - 1][0]
    for c in range(1, m):
        nxt = [float('inf')] * n
        for r in range(n):
            for pr in (r, r + 1):
                if pr < n:
                    nxt[r] = min(nxt[r], best[pr] + grid[r][c])
        best = nxt
    return best[n - 1]
