from collections import deque


def count_within_k(n, edges, k, marked):
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    def distances(source):
        dist = [-1] * n
        dist[source] = 0
        queue = deque([source])
        while queue:
            node = queue.popleft()
            for nxt in adj[node]:
                if dist[nxt] < 0:
                    dist[nxt] = dist[node] + 1
                    queue.append(nxt)
        return dist

    d0 = distances(marked[0])
    a = max(marked, key=lambda m: d0[m])
    da = distances(a)
    b = max(marked, key=lambda m: da[m])
    db = distances(b)
    count = 0
    for v in range(n):
        worst = max(da[v], db[v])  # how far v's farthest marked node is
        if worst < k:
            count += 1
    return count
