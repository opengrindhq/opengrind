def alternating_rings(n: int, m: int) -> list[list[str]]:
    grid = []
    for i in range(n):
        row = []
        for j in range(m):
            ring = min(i, j, n - 1 - i, m - 1 - j)
            row.append('X' if ring % 2 == 0 else '0')
        grid.append(row)
    return grid
