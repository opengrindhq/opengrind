import heapq


def find_cheapest_price(n, flights, src, dst, k):
    # Wrong on purpose: k is ignored, so the cheapest trip with any number of stops wins.
    graph = [[] for _ in range(n)]
    for a, b, price in flights:
        graph[a].append((b, price))
    best = [float("inf")] * n
    best[src] = 0
    heap = [(0, src)]
    while heap:
        cost, node = heapq.heappop(heap)
        if cost > best[node]:
            continue
        for nxt, price in graph[node]:
            if cost + price < best[nxt]:
                best[nxt] = cost + price
                heapq.heappush(heap, (cost + price, nxt))
    return best[dst] if best[dst] < float("inf") else -1
