def count_adjacent_ones(grid: list[list[int]]) -> int:
    # Wrong on purpose: a 1 that touches several zeros is counted only once.
    n, m = len(grid), len(grid[0])
    total = 0
    for i in range(n):
        for j in range(m):
            if grid[i][j] != 1:
                continue
            for di, dj in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                r, c = i + di, j + dj
                if 0 <= r < n and 0 <= c < m and grid[r][c] == 0:
                    total += 1
                    break
    return total
