def find_safe_walk(grid: list[list[int]], health: int) -> bool:
    m, n = len(grid), len(grid[0])
    best = [[float("inf")] * n for _ in range(m)]
    best[0][0] = grid[0][0]
    moves = ((-1, 0), (1, 0), (0, -1), (0, 1))
    sweep = 0
    lowered = 1  # so that the first sweep runs
    while lowered > 0:
        sweep += 1
        lowered = 0
        for i in range(m):
            for j in range(n):
                lowest = min([best[i + di][j + dj] for di, dj in moves if 0 <= i + di < m and 0 <= j + dj < n])
                cost = lowest + grid[i][j]
                if cost < best[i][j]:
                    best[i][j] = cost
                    lowered += 1
    return best[m - 1][n - 1] < health
