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
    if n % 2 == 1:
        return siamese(n)
    if n % 4 == 0:
        grid = [[i * n + j + 1 for j in range(n)] for i in range(n)]
        for i in range(n):
            for j in range(n):
                if (i % 4 in (0, 3)) == (j % 4 in (0, 3)):
                    grid[i][j] = n * n + 1 - grid[i][j]
        return grid
    m, k = n // 2, (n - 2) // 4
    a = siamese(m)
    grid = [[0] * n for _ in range(n)]
    for i in range(m):
        for j in range(m):
            grid[i][j] = a[i][j]
            grid[i][j + m] = a[i][j] + 2 * m * m
            grid[i + m][j] = a[i][j] + 3 * m * m
            grid[i + m][j + m] = a[i][j] + m * m
    for i in range(m):
        # Wrong on purpose: the middle row swaps the same left columns as every other row.
        for j in range(n):
            if j <= k - 1 or j >= n - k + 1:
                grid[i][j], grid[i + m][j] = grid[i + m][j], grid[i][j]
    return grid
