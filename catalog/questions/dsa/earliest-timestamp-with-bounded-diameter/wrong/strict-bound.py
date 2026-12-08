def earliest_time(n: int, edges: list[list[int]], k: int) -> int:
    # Wrong on purpose: wants the longest shortest path strictly below k.
    edges = sorted(edges)

    def good(count):
        adj = [[] for _ in range(n)]
        for _, a, b in edges[:count]:
            adj[a].append(b)
            adj[b].append(a)
        for s in range(n):
            dist = [-1] * n
            dist[s] = 0
            queue = [s]
            for u in queue:
                for v in adj[u]:
                    if dist[v] < 0:
                        dist[v] = dist[u] + 1
                        queue.append(v)
            if len(queue) < n or dist[queue[-1]] >= k:
                return False
        return True

    if not good(len(edges)):
        return -1
    lo, hi = 0, len(edges) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if good(mid + 1):
            hi = mid
        else:
            lo = mid + 1
    return edges[lo][0]
