from collections import deque


def shortest_dag_distances(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    indegree = [0] * n
    for u, v, w in edges:
        adj[u].append((v, w))
        indegree[v] += 1

    order = []
    ready = deque(v for v in range(n) if indegree[v] == 0)
    while ready:
        v = ready.popleft()
        order.append(v)
        for to, _ in adj[v]:
            indegree[to] -= 1
            if indegree[to] == 0:
                ready.append(to)

    dist = [-1] * n
    dist[0] = 0
    for v in order:
        if dist[v] == -1:
            continue
        for to, w in adj[v]:
            candidate = dist[v] + w
            if dist[to] == -1 or candidate < dist[to]:
                dist[to] = candidate
    return dist
