from collections import deque


def shortest_distance(maze, start, destination):
    # Wrong on purpose: it counts cells, but keeps the first distance each stop gets and never lowers it.
    INF = float("inf")
    best = [[INF] * len(maze[0]) for _ in maze]
    best[start[0]][start[1]] = 0
    queue = deque([(start[0], start[1])])
    while queue:
        r, c = queue.popleft()
        dist, found = best[r][c], []
        if [r, c] == destination:
            return dist
        for dr, dc in [(0, -1), (0, 1), (-1, 0), (1, 0)]:
            nr, nc, cells = r, c, 0
            while maze[nr + dr][nc + dc] == 0:  # the border is all walls
                nr, nc, cells = nr + dr, nc + dc, cells + 1
            if best[nr][nc] == INF:
                found.append((nr, nc, cells, dist + cells))
                best[nr][nc] = dist + cells
                queue.append((nr, nc))
    return -1
