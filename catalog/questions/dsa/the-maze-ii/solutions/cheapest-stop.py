import heapq

DIRS = [(-1, 0), (1, 0), (0, -1), (0, 1)]


def shortest_distance(maze, start, destination):
    rows, cols = len(maze), len(maze[0])
    INF = float("inf")
    target = tuple(destination)
    best = [[INF] * cols for _ in range(rows)]  # the shortest distance found so far to each stop
    best[start[0]][start[1]] = 0
    heap = [(0, start[0], start[1])]
    while heap:
        dist, r, c = heapq.heappop(heap)
        found = []  # the rolls from here that find a shorter way: the stop, cells, new total, old total
        if (r, c) == target:
            return dist
        if dist > best[r][c]:
            continue  # a shorter way here was already taken
        for dr, dc in DIRS:
            nr, nc, cells = r, c, 0
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc, cells = nr + dr, nc + dc, cells + 1
            total = dist + cells  # a roll costs the number of cells it covers
            if cells and total < best[nr][nc]:
                found.append((nr, nc, cells, total, best[nr][nc]))
                best[nr][nc] = total
                heapq.heappush(heap, (total, nr, nc))
    return -1
