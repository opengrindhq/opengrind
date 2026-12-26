from collections import deque


def tree_diameter(n, edges):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    best = 0
    for start in range(n):
        dist = [-1] * n
        dist[start] = 0
        queue = deque([start])
        far = start
        while queue:
            node = queue.popleft()
            far = node  # the queue gives the nearest first, so the last one out is a farthest node
            for nxt in adj[node]:
                if dist[nxt] < 0:
                    dist[nxt] = dist[node] + 1
                    queue.append(nxt)
        reach = dist[far]
        best = max(best, reach)
    return best
