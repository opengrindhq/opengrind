import heapq


def mark_shortest_edges(n: int, edges: list[list[int]]) -> list[bool]:
    # Wrong on purpose: an edge on a shortest route to its own end is taken to be on one to the last node.
    adj = [[] for _ in range(n)]
    for a, b, w in edges:
        adj[a].append((b, w))
        adj[b].append((a, w))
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
                heapq.heappush(heap, (dist[v], v))
    if dist[n - 1] == float("inf"):
        return [False] * len(edges)
    return [dist[a] + w == dist[b] or dist[b] + w == dist[a] for a, b, w in edges]
