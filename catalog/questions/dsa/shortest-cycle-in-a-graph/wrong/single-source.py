from collections import deque


def find_shortest_cycle(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: one search from vertex 0 only, so a loop that does not pass near vertex 0 is measured badly or missed.
    adjacency = [[] for _ in range(n)]
    for u, v in edges:
        adjacency[u].append(v)
        adjacency[v].append(u)
    distance = [-1] * n
    came_from = [-1] * n
    distance[0] = 0
    best = None
    queue = deque([0])
    while queue:
        u = queue.popleft()
        for v in adjacency[u]:
            if distance[v] == -1:
                distance[v] = distance[u] + 1
                came_from[v] = u
                queue.append(v)
            elif v != came_from[u]:
                length = distance[u] + distance[v] + 1
                if best is None or length < best:
                    best = length
    return -1 if best is None else best
