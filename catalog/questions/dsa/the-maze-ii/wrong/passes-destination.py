import heapq


def shortest_distance(maze, start, destination):
    # Wrong on purpose: a roll that goes over the destination counts as stopping there.
    rows, cols = len(maze), len(maze[0])
    target = tuple(destination)
    best = {tuple(start): 0}
    heap = [(0, tuple(start))]
    while heap:
        dist, (r, c) = heapq.heappop(heap)
        if dist > best[(r, c)]:
            continue
        for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            nr, nc, cells = r, c, 0
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
                cells += 1
                if (nr, nc) == target:
                    return dist + cells
            if cells and dist + cells < best.get((nr, nc), float("inf")):
                best[(nr, nc)] = dist + cells
                heapq.heappush(heap, (dist + cells, (nr, nc)))
    return -1
