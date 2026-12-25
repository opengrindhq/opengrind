from collections import deque


def count_within_k(n, edges, k, marked):
    # Wrong on purpose: the only search is from the first marked node.
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    dist = [-1] * n
    dist[marked[0]] = 0
    queue = deque([marked[0]])
    while queue:
        node = queue.popleft()
        for nxt in adj[node]:
            if dist[nxt] < 0:
                dist[nxt] = dist[node] + 1
                queue.append(nxt)
    return sum(1 for v in range(n) if dist[v] < k)
