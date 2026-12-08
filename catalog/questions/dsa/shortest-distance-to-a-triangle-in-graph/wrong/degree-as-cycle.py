from collections import deque


def triangle_distances(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: any node with two neighbours is treated as part of the triangle.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    dist = [-1] * n
    q = deque()
    for i in range(n):
        if len(adj[i]) >= 2:
            dist[i] = 0
            q.append(i)
    while q:
        u = q.popleft()
        for w in adj[u]:
            if dist[w] == -1:
                dist[w] = dist[u] + 1
                q.append(w)
    return dist
