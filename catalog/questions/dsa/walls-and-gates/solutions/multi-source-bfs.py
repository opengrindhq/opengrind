def fill_distances(rooms: list[list[int]]) -> None:
    INF = 2147483647  # an open room with no distance yet
    m, n = len(rooms), len(rooms[0])
    queue = []
    for r in range(m):
        for c in range(n):
            if rooms[r][c] == 0:
                queue.append((r, c))
    head = 0
    while head < len(queue):
        r, c = queue[head]
        head += 1
        distance = rooms[r][c] + 1
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n and rooms[nr][nc] == INF:
                rooms[nr][nc] = distance
                queue.append((nr, nc))
