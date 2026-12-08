def count_paths(grid: list[list[int]]) -> int:
    MOD = 10**9 + 7
    m, n = len(grid), len(grid[0])
    # Biggest values first, so every strictly bigger neighbour is finished before its smaller neighbour.
    cells = sorted(((grid[i][j], i, j) for i in range(m) for j in range(n)), reverse=True)
    ways = [[0] * n for _ in range(m)]
    total = 0
    for v, i, j in cells:
        # The cell alone, plus every increasing path that continues into a bigger neighbour.
        count = 1
        for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
            if 0 <= ni < m and 0 <= nj < n and grid[ni][nj] > v:
                count += ways[ni][nj]
        ways[i][j] = count % MOD
        total = (total + ways[i][j]) % MOD
    return total
