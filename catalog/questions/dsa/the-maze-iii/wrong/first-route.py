import heapq

ROLLS = [("u", -1, 0), ("d", 1, 0), ("l", 0, -1), ("r", 0, 1)]


def shortest_instructions(maze, ball, hole):
    # Wrong on purpose: among routes of equal distance, keeps the first one found.
    rows, cols = len(maze), len(maze[0])
    INF = float("inf")
    target = tuple(hole)
    best = [[(INF, "")] * cols for _ in range(rows)]
    best[ball[0]][ball[1]] = (0, "")
    heap = [(0, ball[0], ball[1])]
    while heap:
        dist, r, c = heapq.heappop(heap)
        found = []  # the shorter or equally short routes: where each ends, cells, distance, letters, the letters kept there
        if best[r][c][0] != dist:
            continue
        letters = best[r][c][1]
        if (r, c) == target:
            return letters
        for letter, dr, dc in ROLLS:
            nr, nc, cells = r, c, 0
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc, cells = nr + dr, nc + dc, cells + 1
                if (nr, nc) == target:
                    break
            total, route = dist + cells, letters + letter
            if cells and total < best[nr][nc][0]:
                best[nr][nc] = (total, route)
                heapq.heappush(heap, (total, nr, nc))
            if cells and total == best[nr][nc][0]:  # a tie never replaces the letters already there
                found.append((nr, nc, cells, total, route, best[nr][nc][1]))
    return "impossible"
