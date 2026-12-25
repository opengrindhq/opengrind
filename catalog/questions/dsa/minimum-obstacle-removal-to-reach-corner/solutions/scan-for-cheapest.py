def minimum_obstacles(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    cells = rows * cols
    INF = float("inf")
    cost = [INF] * cells
    cost[0] = 0
    done = [False] * cells
    for turn in range(1, cells + 1):
        # Find the unfinished cell that is cheapest to reach, by looking at every cell.
        best, at = INF, -1
        for i in range(cells):
            if not done[i] and cost[i] < best:
                best, at = cost[i], i
        if at == -1:
            break
        done[at] = True
        r, c = divmod(at, cols)
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                nxt = nr * cols + nc
                if not done[nxt] and best + grid[nr][nc] < cost[nxt]:
                    cost[nxt] = best + grid[nr][nc]
    return cost[cells - 1]
