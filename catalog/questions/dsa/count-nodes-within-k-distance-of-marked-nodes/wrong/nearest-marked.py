from collections import deque


def count_within_k(n, edges, k, marked):
    # Wrong on purpose: one search from all marked nodes, so each node gets only its distance to the nearest one.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    dist = [-1] * n
    queue = deque()
    for m in marked:
        dist[m] = 0
        queue.append(m)
    while queue:
        node = queue.popleft()
        for nxt in adj[node]:
            if dist[nxt] < 0:
                dist[nxt] = dist[node] + 1
                queue.append(nxt)
    count = 0
    for v in range(n):
        nearest = dist[v]
        if nearest < k:
            count += 1
    return count
