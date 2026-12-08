def count_paths(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    total = 0
    for si in range(m):
        for sj in range(n):
            # Walk every increasing path that starts here, one cell at a time.
            stack = [(si, sj)]
            while stack:
                i, j = stack.pop()
                total += 1
                for ni, nj in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
                    if 0 <= ni < m and 0 <= nj < n and grid[ni][nj] > grid[i][j]:
                        stack.append((ni, nj))
    return total % (10**9 + 7)
