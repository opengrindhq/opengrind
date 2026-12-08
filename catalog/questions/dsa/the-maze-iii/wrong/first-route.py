import heapq


def shortest_instructions(maze, ball, hole):
    # Wrong on purpose: among routes of equal distance, keeps the first one found.
    rows, cols = len(maze), len(maze[0])
    target = tuple(hole)
    dist = {tuple(ball): 0}
    route = {tuple(ball): ""}
    heap = [(0, tuple(ball))]
    while heap:
        d, (r, c) = heapq.heappop(heap)
        if dist[(r, c)] != d:
            continue
        if (r, c) == target:
            return route[(r, c)]
        for letter, dr, dc in [("u", -1, 0), ("d", 1, 0), ("l", 0, -1), ("r", 0, 1)]:
            cells = []
            nr, nc = r, c
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
                cells.append((nr, nc))
                if (nr, nc) == target:
                    break
            if not cells:
                continue
            end = cells[-1]
            if end not in dist or d + len(cells) < dist[end]:
                dist[end] = d + len(cells)
                route[end] = route[(r, c)] + letter
                heapq.heappush(heap, (dist[end], end))
    return "impossible"
