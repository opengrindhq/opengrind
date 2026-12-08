def count_paths(w: int, h: int, a: int, b: int) -> list[int]:
    # Wrong on purpose: the rows never stop at the grid edge, so paths can leave the grid.
    mod = 1_000_000_007
    rows = 2 * (w + h) + 1
    mid = w + h
    ways = [[0] * rows for _ in range(w)]
    ways[0][mid] = 1
    for x in range(1, w):
        for y in range(rows):
            ways[x][y] = sum(ways[x - 1][py] for py in (y - 1, y, y + 1) if 0 <= py < rows) % mod
    back = [[0] * rows for _ in range(w)]
    back[w - 1][mid] = 1
    for x in range(w - 2, -1, -1):
        for y in range(rows):
            back[x][y] = sum(back[x + 1][ny] for ny in (y - 1, y, y + 1) if 0 <= ny < rows) % mod
    return [ways[w - 1][mid], ways[a][b + mid] * back[a][b + mid] % mod]
