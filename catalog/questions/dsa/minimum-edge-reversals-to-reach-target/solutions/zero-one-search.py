from collections import deque


def min_reversals(n: int, edges: list[list[int]], start: int, target: int) -> int:
    forward = [[] for _ in range(n)]
    backward = [[] for _ in range(n)]
    for u, v in edges:
        forward[u].append(v)
        backward[v].append(u)
    INF = 10**9
    dist = [INF] * n
    dist[start] = 0
    dq = deque([start])
    while dq:
        u = dq.popleft()
        for v in forward[u]:
            if dist[u] < dist[v]:
                dist[v] = dist[u]
                dq.appendleft(v)
        for w in backward[u]:
            if dist[u] + 1 < dist[w]:
                dist[w] = dist[u] + 1
                dq.append(w)
    return dist[target] if dist[target] < INF else -1
