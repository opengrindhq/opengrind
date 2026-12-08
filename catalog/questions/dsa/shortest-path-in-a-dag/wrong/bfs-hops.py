from collections import deque


def shortest_dag_distances(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: a breadth-first walk counts edges, so every edge costs 1 whatever its weight.
    adj = [[] for _ in range(n)]
    for u, v, _ in edges:
        adj[u].append(v)
    dist = [-1] * n
    dist[0] = 0
    queue = deque([0])
    while queue:
        v = queue.popleft()
        for to in adj[v]:
            if dist[to] == -1:
                dist[to] = dist[v] + 1
                queue.append(to)
    return dist
