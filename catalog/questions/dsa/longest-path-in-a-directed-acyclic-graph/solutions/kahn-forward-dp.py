from collections import deque


def longest_path(vertices: int, edges: list[list[int]], source: int) -> int:
    adj = [[] for _ in range(vertices)]
    indegree = [0] * vertices
    for x, y in edges:
        adj[x].append(y)
        indegree[y] += 1
    queue = deque(v for v in range(vertices) if indegree[v] == 0)
    order = []
    while queue:
        v = queue.popleft()
        order.append(v)
        for w in adj[v]:
            indegree[w] -= 1
            if indegree[w] == 0:
                queue.append(w)
    dist = [-1] * vertices
    dist[source] = 0
    for v in order:
        if dist[v] < 0:
            continue
        for w in adj[v]:
            candidate = dist[v] + 1
            dist[w] = max(dist[w], candidate)
    return max(dist)
