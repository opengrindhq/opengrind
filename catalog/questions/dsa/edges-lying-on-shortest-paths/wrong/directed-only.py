import heapq


def mark_shortest_edges(n: int, edges: list[list[int]]) -> list[bool]:
    # Wrong on purpose: every edge is treated as one-way, from its first node to its second.
    forward = [[] for _ in range(n)]
    backward = [[] for _ in range(n)]
    for a, b, w in edges:
        forward[a].append((b, w))
        backward[b].append((a, w))

    def shortest(graph, source):
        dist = [float("inf")] * n
        dist[source] = 0
        heap = [(0, source)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, w in graph[u]:
                if d + w < dist[v]:
                    dist[v] = d + w
                    heapq.heappush(heap, (dist[v], v))
        return dist

    from_start = shortest(forward, 0)
    to_end = shortest(backward, n - 1)
    best = from_start[n - 1]
    if best == float("inf"):
        return [False] * len(edges)
    return [from_start[a] + w + to_end[b] == best for a, b, w in edges]
