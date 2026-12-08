def surface_area(grid: list[list[int]]) -> int:
    # Wrong on purpose: every cell gets a top and a bottom, even the empty ones.
    n = len(grid)
    total = 0
    for i in range(n):
        for j in range(n):
            v = grid[i][j]
            total += 2
            for di, dj in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                ni, nj = i + di, j + dj
                neighbour = grid[ni][nj] if 0 <= ni < n and 0 <= nj < n else 0
                total += max(0, v - neighbour)
    return total
