def count_servers(grid: list[list[int]]) -> int:
    # Wrong on purpose: only the four touching cells count as company.
    m, n = len(grid), len(grid[0])
    total = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] != 1:
                continue
            for di, dj in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                a, b = i + di, j + dj
                if 0 <= a < m and 0 <= b < n and grid[a][b] == 1:
                    total += 1
                    break
    return total
