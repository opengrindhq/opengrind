def alternating_rings(n: int, m: int) -> list[list[str]]:
    grid = [[''] * m for _ in range(n)]
    for ring in range((min(n, m) + 1) // 2):
        bottom = n - 1 - ring
        right = m - 1 - ring
        ch = 'X' if ring % 2 == 0 else '0'
        for i in range(ring, bottom + 1):
            for j in range(ring, right + 1):
                grid[i][j] = ch
    return grid
