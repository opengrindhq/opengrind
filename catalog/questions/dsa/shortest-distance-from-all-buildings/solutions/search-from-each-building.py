from collections import deque


def shortest_distance(grid):
    m, n = len(grid), len(grid[0])
    total = [[0] * n for _ in range(m)]
    reach = [[0] * n for _ in range(m)]
    buildings = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] != 1:
                continue
            buildings += 1
            dist = [[-1] * n for _ in range(m)]
            dist[r][c] = 0
            queue = deque([(r, c)])
            while queue:
                x, y = queue.popleft()
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < m and 0 <= ny < n and grid[nx][ny] == 0 and dist[nx][ny] == -1:
                        dist[nx][ny] = dist[x][y] + 1
                        total[nx][ny] += dist[nx][ny]
                        reach[nx][ny] += 1
                        queue.append((nx, ny))

    best = -1
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 0 and reach[r][c] == buildings:
                if best == -1 or total[r][c] < best:
                    best = total[r][c]
    return best
