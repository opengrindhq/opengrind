def alternating_rings(n: int, m: int) -> list[list[str]]:
    grid = [[''] * m for _ in range(n)]
    for i in range(n):
        for j in range(m):
            up, down = i, n - 1 - i
            left, right = j, m - 1 - j
            ring = min(up, down, left, right)
            grid[i][j] = 'X' if ring % 2 == 0 else '0'
    return grid
