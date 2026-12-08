def count_paths(grid: list[list[int]]) -> int:
    # Wrong on purpose: only steps down and to the right are followed.
    MOD = 10**9 + 7
    m, n = len(grid), len(grid[0])
    cells = sorted(((grid[i][j], i, j) for i in range(m) for j in range(n)), reverse=True)
    ways = [[0] * n for _ in range(m)]
    total = 0
    for v, i, j in cells:
        count = 1
        for ni, nj in ((i + 1, j), (i, j + 1)):
            if ni < m and nj < n and grid[ni][nj] > v:
                count += ways[ni][nj]
        ways[i][j] = count % MOD
        total = (total + ways[i][j]) % MOD
    return total
