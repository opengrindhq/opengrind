def alternating_rings(n: int, m: int) -> list[list[str]]:
    # Wrong on purpose: the ring is measured from the top and left edges only.
    grid = [[''] * m for _ in range(n)]
    for i in range(n):
        for j in range(m):
            ring = min(i, j)
            grid[i][j] = 'X' if ring % 2 == 0 else '0'
    return grid
