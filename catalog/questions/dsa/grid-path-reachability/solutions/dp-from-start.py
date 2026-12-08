def can_reach(grid: list[list[int]], x: int, y: int) -> bool:
    n = len(grid)
    reach = [[False] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 0:
                continue
            if r == 0 and c == 0:
                reach[r][c] = True
            elif (r > 0 and reach[r - 1][c]) or (c > 0 and reach[r][c - 1]):
                reach[r][c] = True
    return reach[x][y]
