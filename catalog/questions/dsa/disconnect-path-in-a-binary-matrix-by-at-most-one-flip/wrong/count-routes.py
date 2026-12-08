def is_possible_to_cut_path(grid: list[list[int]]) -> bool:
    # Wrong on purpose: only a grid with at most one route counts as cuttable with one flip.
    m, n = len(grid), len(grid[0])
    ways = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 0:
                continue
            if i == 0 and j == 0:
                ways[i][j] = 1
                continue
            total = (ways[i - 1][j] if i > 0 else 0) + (ways[i][j - 1] if j > 0 else 0)
            ways[i][j] = min(total, 2)
    return ways[m - 1][n - 1] <= 1
