from collections import deque


def shortest_alternating_paths(n: int, red_edges: list[list[int]], blue_edges: list[list[int]]) -> list[int]:
    out = [[[] for _ in range(n)], [[] for _ in range(n)]]
    for a, b in red_edges:
        out[0][a].append(b)
    for a, b in blue_edges:
        out[1][a].append(b)
    # One mark per node, whatever color the walk arrived with.
    dist = [-1] * n
    dist[0] = 0
    queue = deque([(0, 0), (0, 1)])
    while queue:
        v, need = queue.popleft()
        for w in out[need][v]:
            if dist[w] == -1:
                dist[w] = dist[v] + 1
                queue.append((w, 1 - need))
    return dist
