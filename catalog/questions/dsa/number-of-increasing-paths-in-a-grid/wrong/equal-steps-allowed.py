def count_paths(grid: list[list[int]]) -> int:
    # Wrong on purpose: a neighbour holding an equal number is treated as a valid step.
    MOD = 10**9 + 7
    m, n = len(grid), len(grid[0])
    cells = sorted(((grid[i][j], i, j) for i in range(m) for j in range(n)), reverse=True)
    ways = [[0] * n for _ in range(m)]
    done = [[False] * n for _ in range(m)]
    total = 0
    for v, i, j in cells:
        count = 1
        for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
            if 0 <= ni < m and 0 <= nj < n and done[ni][nj] and grid[ni][nj] >= v:
                count += ways[ni][nj]
        ways[i][j] = count % MOD
        done[i][j] = True
        total = (total + ways[i][j]) % MOD
    return total
