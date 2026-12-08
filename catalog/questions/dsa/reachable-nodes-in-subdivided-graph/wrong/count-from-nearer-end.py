import heapq


def reachable_nodes(edges, max_moves, n):
    adj = [[] for _ in range(n)]
    for u, v, cnt in edges:
        adj[u].append((v, cnt + 1))
        adj[v].append((u, cnt + 1))
    dist = [float("inf")] * n
    dist[0] = 0
    heap = [(0, 0)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, w in adj[u]:
            if d + w < dist[v]:
                dist[v] = d + w
                heapq.heappush(heap, (d + w, v))
    reachable = sum(1 for d in dist if d <= max_moves)
    for u, v, cnt in edges:
        nearer = min(dist[u], dist[v])
        reachable += min(cnt, max(0, max_moves - nearer))
    return reachable
