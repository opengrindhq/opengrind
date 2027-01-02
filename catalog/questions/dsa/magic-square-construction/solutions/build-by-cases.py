def siamese(m):
    grid = [[0] * m for _ in range(m)]
    r, c = 0, m // 2
    for v in range(1, m * m + 1):
        grid[r][c] = v
        nr, nc = (r - 1) % m, (c + 1) % m
        if grid[nr][nc]:
            nr, nc = (r + 1) % m, c
        r, c = nr, nc
    return grid


def magic_square(n):
    if n == 2:
        return []
    blocks = [[0]] if n % 2 == 1 else [[0, 2], [3, 1]]
    m = n // len(blocks)
    small = siamese(m) if n % 4 != 0 else []
    grid = []
    for i in range(n):
        if n % 4 == 0:
            grid.append([i * n + j + 1 for j in range(n)])
        else:
            grid.append([small[i % m][j % m] + blocks[i // m][j // m] * m * m for j in range(n)])
    if n % 4 == 0:
        for i in range(n):
            for j in range(n):
                if (i % 4 in (0, 3)) == (j % 4 in (0, 3)):
                    grid[i][j] = n * n + 1 - grid[i][j]
        return grid
    if n % 2 == 1:
        return grid
    k = (n - 2) // 4
    for i in range(m):
        lo, hi = (1, k) if i == m // 2 else (0, k - 1)
        for j in range(n):
            if lo <= j <= hi or j >= n - k + 1:
                grid[i][j], grid[i + m][j] = grid[i + m][j], grid[i][j]
    return grid
