def fill_distances(rooms):
    INF = 2147483647
    m, n = len(rooms), len(rooms[0])

    def walk(r, c, steps):
        if not (0 <= r < m and 0 <= c < n) or rooms[r][c] != INF:
            return
        rooms[r][c] = steps
        walk(r + 1, c, steps + 1)
        walk(r - 1, c, steps + 1)
        walk(r, c + 1, steps + 1)
        walk(r, c - 1, steps + 1)

    for r in range(m):
        for c in range(n):
            if rooms[r][c] == 0:
                walk(r + 1, c, 1)
                walk(r - 1, c, 1)
                walk(r, c + 1, 1)
                walk(r, c - 1, 1)
