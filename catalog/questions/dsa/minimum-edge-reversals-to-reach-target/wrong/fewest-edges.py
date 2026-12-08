from collections import deque


def min_reversals(n: int, edges: list[list[int]], start: int, target: int) -> int:
    # Wrong on purpose: counts the edges on the shortest route, in either direction, as if each cost one.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    dist = [-1] * n
    dist[start] = 0
    queue = deque([start])
    while queue:
        u = queue.popleft()
        for v in adj[u]:
            if dist[v] == -1:
                dist[v] = dist[u] + 1
                queue.append(v)
    return dist[target]
