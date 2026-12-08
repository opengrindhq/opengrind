import heapq


def minimum_weight(n: int, edges: list[list[int]], src1: int, src2: int, dest: int) -> int:
    # Wrong on purpose: prices the two routes on their own, so a shared stretch is paid for twice.
    INF = 1 << 62
    graph = [[] for _ in range(n)]
    for a, b, w in edges:
        graph[a].append((b, w))

    def cheapest(start):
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
        return dist[dest]

    total = cheapest(src1) + cheapest(src2)
    return -1 if total >= INF else total
