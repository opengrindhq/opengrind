def count_paths(w: int, h: int, a: int, b: int) -> list[int]:
    mod = 1_000_000_007
    # ways[x][y]: paths from (0, 0) to (x, y)
    ways = [[0] * h for _ in range(w)]
    ways[0][0] = 1
    for x in range(1, w):
        for y in range(h):
            ways[x][y] = sum(ways[x - 1][py] for py in (y - 1, y, y + 1) if 0 <= py < h) % mod
    # back[x][y]: paths from (x, y) to (w - 1, 0)
    back = [[0] * h for _ in range(w)]
    back[w - 1][0] = 1
    for x in range(w - 2, -1, -1):
        for y in range(h):
            back[x][y] = sum(back[x + 1][ny] for ny in (y - 1, y, y + 1) if 0 <= ny < h) % mod
    return [ways[w - 1][0], ways[a][b] * back[a][b] % mod]
