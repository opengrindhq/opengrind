import heapq

DIRS = [(-1, 0), (1, 0), (0, -1), (0, 1)]


def shortest_distance(maze, start, destination):
    rows, cols = len(maze), len(maze[0])
    target = tuple(destination)
    best = {tuple(start): 0}
    heap = [(0, tuple(start))]
    while heap:
        dist, (r, c) = heapq.heappop(heap)
        if (r, c) == target:
            return dist
        if dist > best[(r, c)]:
            continue
        for dr, dc in DIRS:
            nr, nc, cells = r, c, 0
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
                cells += 1
            # A roll costs the number of cells it covers.
            if cells and dist + cells < best.get((nr, nc), float("inf")):
                best[(nr, nc)] = dist + cells
                heapq.heappush(heap, (dist + cells, (nr, nc)))
    return -1
