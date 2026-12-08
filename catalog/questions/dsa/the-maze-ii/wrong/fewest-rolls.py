from collections import deque


def shortest_distance(maze, start, destination):
    # Wrong on purpose: each roll counts as one step, however many cells it covers.
    rows, cols = len(maze), len(maze[0])
    dist = {tuple(start): 0}
    queue = deque([tuple(start)])
    while queue:
        r, c = queue.popleft()
        for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            nr, nc = r, c
            while 0 <= nr + dr < rows and 0 <= nc + dc < cols and maze[nr + dr][nc + dc] == 0:
                nr, nc = nr + dr, nc + dc
            if (nr, nc) != (r, c) and (nr, nc) not in dist:
                dist[(nr, nc)] = dist[(r, c)] + 1
                queue.append((nr, nc))
    return dist.get(tuple(destination), -1)
