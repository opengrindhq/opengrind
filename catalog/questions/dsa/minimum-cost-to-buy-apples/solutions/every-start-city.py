import heapq


def min_cost_from_each_city(n: int, roads: list[list[int]], apple_cost: list[int], k: int) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v, w in roads:
        adj[u].append((v, w))
        adj[v].append((u, w))
    answer = []
    for start in range(n):
        dist = [float("inf")] * n
        dist[start] = 0
        heap = [(0, start)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, w in adj[u]:
                if d + w < dist[v]:
                    dist[v] = d + w
                    heapq.heappush(heap, (dist[v], v))
        totals = [(k + 1) * dist[city] + apple_cost[city] for city in range(n)]
        best = min(totals)
        answer.append(best)
    return answer
