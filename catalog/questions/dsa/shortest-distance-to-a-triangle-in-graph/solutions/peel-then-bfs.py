from collections import deque


def triangle_distances(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    deg = [0] * n
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
        deg[u] += 1
        deg[v] += 1
    # A leaf has one neighbour, so it can't be on the triangle. Removing it may make a new leaf.
    removed = [False] * n
    leaves = [i for i in range(n) if deg[i] == 1]
    while leaves:
        leaf = leaves.pop()
        removed[leaf] = True
        still_here = [w for w in adj[leaf] if not removed[w]]  # one node at most
        for neighbour in still_here:
            deg[neighbour] -= 1
            if deg[neighbour] == 1:
                leaves.append(neighbour)
    # A node that never had an edge is still here too, so ask for two neighbours.
    triangle = [i for i in range(n) if not removed[i] and deg[i] >= 2]
    dist = [-1] * n
    for i in triangle:
        dist[i] = 0
    queue = deque(triangle)
    while queue:
        node = queue.popleft()
        for near in adj[node]:
            if dist[near] == -1:
                dist[near] = dist[node] + 1
                queue.append(near)
    return dist
