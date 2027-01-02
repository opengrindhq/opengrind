import heapq


def minimum_weight(n: int, edges: list[list[int]], src1: int, src2: int, dest: int) -> int:
    INF = float("inf")
    forward = [[] for _ in range(n)]
    backward = [[] for _ in range(n)]
    for a, b, w in edges:
        forward[a].append((b, w))
        backward[b].append((a, w))

    def dijkstra(graph, start):
        dist = [INF] * n
        dist[start] = 0
        heap = [(0, start)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, w in graph[u]:
                if d + w < dist[v]:
                    dist[v] = d + w
                    heapq.heappush(heap, (dist[v], v))
        return dist

    from_src1 = dijkstra(forward, src1)
    from_src2 = dijkstra(forward, src2)
    to_dest = dijkstra(backward, dest)
    best = INF
    for v in range(n):
        total = from_src1[v] + from_src2[v] + to_dest[v]
        best = min(best, total)
    return -1 if best >= INF else best
