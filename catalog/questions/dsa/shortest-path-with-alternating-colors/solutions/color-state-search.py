from collections import deque


def shortest_alternating_paths(n: int, red_edges: list[list[int]], blue_edges: list[list[int]]) -> list[int]:
    # out[c][v]: the nodes reached from v by an edge of color c (0 red, 1 blue)
    out = [[[] for _ in range(n)], [[] for _ in range(n)]]
    for a, b in red_edges:
        out[0][a].append(b)
    for a, b in blue_edges:
        out[1][a].append(b)
    # dist[c][v]: fewest edges to reach v when the next edge must have color c
    dist = [[-1] * n, [-1] * n]
    queue = deque()
    for c in (0, 1):
        dist[c][0] = 0
        queue.append((0, c))
    while queue:
        v, need = queue.popleft()
        other = 1 - need
        for w in out[need][v]:
            if dist[other][w] == -1:
                dist[other][w] = dist[need][v] + 1
                queue.append((w, other))
    answer = []
    for x in range(n):
        options = [dist[c][x] for c in (0, 1) if dist[c][x] != -1]
        answer.append(min(options) if options else -1)
    return answer
