from collections import deque


def shortest_distances(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: each edge is only recorded from its first vertex to its second.
    neighbors = [[] for _ in range(n)]
    for u, v in edges:
        neighbors[u].append(v)
    dist = [-1] * n
    dist[0] = 0
    queue = deque([0])
    while queue:
        node = queue.popleft()
        for nxt in neighbors[node]:
            if dist[nxt] == -1:
                dist[nxt] = dist[node] + 1
                queue.append(nxt)
    return dist
