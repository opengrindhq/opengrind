from collections import deque


def triangle_distances(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    deg = [0] * n
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
        deg[u] += 1
        deg[v] += 1
    # Discard hanging nodes; what is left with two or more neighbours is the triangle.
    removed = [False] * n
    leaves = [i for i in range(n) if deg[i] == 1]
    while leaves:
        u = leaves.pop()
        removed[u] = True
        for w in adj[u]:
            if not removed[w]:
                deg[w] -= 1
                if deg[w] == 1:
                    leaves.append(w)
    dist = [-1] * n
    q = deque()
    for i in range(n):
        if not removed[i] and deg[i] >= 2:
            dist[i] = 0
            q.append(i)
    while q:
        u = q.popleft()
        for w in adj[u]:
            if dist[w] == -1:
                dist[w] = dist[u] + 1
                q.append(w)
    return dist
