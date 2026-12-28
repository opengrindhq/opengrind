def surface_area(grid: list[list[int]]) -> int:
    n = len(grid)
    total = 0
    for i in range(n):
        for j in range(n):
            v = grid[i][j]
            if v == 0:
                continue
            total += 2  # top and bottom
            for di, dj in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                ni, nj = i + di, j + dj
                neighbour = grid[ni][nj] if 0 <= ni < n and 0 <= nj < n else 0
                exposed = max(0, v - neighbour)  # the part of this wall that rises above the neighbour
                total += exposed
    return total
