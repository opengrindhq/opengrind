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
    # Wrong on purpose: the complement fill for sizes divisible by 4 is used for every even size.
    if n == 2:
        return []
    if n % 2 == 1:
        return siamese(n)
    grid = [[i * n + j + 1 for j in range(n)] for i in range(n)]
    for i in range(n):
        for j in range(n):
            if (i % 4 in (0, 3)) == (j % 4 in (0, 3)):
                grid[i][j] = n * n + 1 - grid[i][j]
    return grid
