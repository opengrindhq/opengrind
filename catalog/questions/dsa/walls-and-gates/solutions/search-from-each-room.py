from collections import deque


def fill_distances(rooms: list[list[int]]) -> None:
    INF = 2147483647  # an open room with no distance yet
    m, n = len(rooms), len(rooms[0])
    for r in range(m):
        for c in range(n):
            if rooms[r][c] != INF:
                continue
            seen = {(r, c)}
            queue = deque([(r, c, 0)])
            nearest = INF
            while queue:
                y, x, steps = queue.popleft()
                if rooms[y][x] == 0:
                    nearest = steps
                    break
                for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                    if 0 <= ny < m and 0 <= nx < n and rooms[ny][nx] != -1 and (ny, nx) not in seen:
                        seen.add((ny, nx))
                        queue.append((ny, nx, steps + 1))
            rooms[r][c] = nearest
