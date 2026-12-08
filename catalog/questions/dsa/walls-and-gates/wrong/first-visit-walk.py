INF = 2147483647


def fill_distances(rooms):
    m, n = len(rooms), len(rooms[0])

    def walk(i, j, d):
        if not (0 <= i < m and 0 <= j < n) or rooms[i][j] != INF:
            return
        rooms[i][j] = d
        walk(i + 1, j, d + 1)
        walk(i - 1, j, d + 1)
        walk(i, j + 1, d + 1)
        walk(i, j - 1, d + 1)

    for i in range(m):
        for j in range(n):
            if rooms[i][j] == 0:
                walk(i + 1, j, 1)
                walk(i - 1, j, 1)
                walk(i, j + 1, 1)
                walk(i, j - 1, 1)
