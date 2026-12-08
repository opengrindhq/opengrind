from collections import deque


def count_within_k(n, edges, k, marked):
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    worst = [0] * n
    for source in marked:
        dist = [-1] * n
        dist[source] = 0
        queue = deque([source])
        while queue:
            node = queue.popleft()
            for nxt in adj[node]:
                if dist[nxt] < 0:
                    dist[nxt] = dist[node] + 1
                    queue.append(nxt)
        for v in range(n):
            worst[v] = max(worst[v], dist[v])
    return sum(1 for v in range(n) if worst[v] < k)
