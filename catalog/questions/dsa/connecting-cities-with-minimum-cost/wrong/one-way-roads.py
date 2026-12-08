# Wrong on purpose: stores each road from its first city only, then grows outward from city 1 (Prim's walk).
import heapq


def minimum_cost(n, edges):
    graph = {}
    for u, v, cost in edges:
        graph.setdefault(u, []).append((cost, v))
    seen = {1}
    heap = list(graph.get(1, []))
    heapq.heapify(heap)
    total = 0
    while heap and len(seen) < n:
        cost, city = heapq.heappop(heap)
        if city in seen:
            continue
        seen.add(city)
        total += cost
        for item in graph.get(city, []):
            heapq.heappush(heap, item)
    return total if len(seen) == n else -1
