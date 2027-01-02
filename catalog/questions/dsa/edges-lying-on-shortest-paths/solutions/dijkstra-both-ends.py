import heapq


def mark_shortest_edges(n: int, edges: list[list[int]]) -> list[bool]:
    adj = [[] for _ in range(n)]
    for a, b, w in edges:
        adj[a].append((b, w))
        adj[b].append((a, w))

    def shortest_from(source: int) -> list[float]:
        dist = [float("inf")] * n
        dist[source] = 0
        heap = [(0, source)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, w in adj[u]:
                if d + w < dist[v]:
                    dist[v] = d + w
                    heapq.heappush(heap, (dist[v], v))
        return dist

    from_start = shortest_from(0)
    from_end = shortest_from(n - 1)
    best = from_start[n - 1]
    answer = [False] * len(edges)
    if best == float("inf"):
        return answer
    for i, (a, b, w) in enumerate(edges):
        one_way = from_start[a] + w + from_end[b]
        other_way = from_start[b] + w + from_end[a]
        answer[i] = one_way == best or other_way == best
    return answer
