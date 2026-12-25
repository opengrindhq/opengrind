import heapq

ROLLS = [("d", 1, 0), ("l", 0, -1), ("r", 0, 1), ("u", -1, 0)]


def shortest_instructions(maze, ball, hole):
    rows, cols = len(maze), len(maze[0])
    INF = float("inf")
    target = tuple(hole)
    best = [[(INF, "")] * cols for _ in range(rows)]  # the best route found so far to each cell: distance, letters
    best[ball[0]][ball[1]] = (0, "")
    # Each entry is (distance, letters, row, column): the shortest comes out first, then the smallest letters.
    heap = [(0, "", ball[0], ball[1])]
    while heap:
        dist, letters, r, c = heapq.heappop(heap)
        found = []  # the rolls from here that find a better route: where it ends, cells, new distance and letters, old route
        if best[r][c] != (dist, letters):
            continue  # a better route here replaced this one
        if (r, c) == target:
            return letters
        for letter, dr, dc in ROLLS:
            nr, nc, cells = r, c, 0
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc, cells = nr + dr, nc + dc, cells + 1
                if (nr, nc) == target:
                    break  # the ball drops into the hole, so the roll ends here
            total, route = dist + cells, letters + letter
            if cells and (total, route) < best[nr][nc]:
                found.append((nr, nc, cells, total, route, best[nr][nc]))
                best[nr][nc] = (total, route)
                heapq.heappush(heap, (total, route, nr, nc))
    return "impossible"
