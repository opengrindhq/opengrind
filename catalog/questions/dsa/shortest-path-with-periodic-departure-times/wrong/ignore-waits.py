import heapq


def earliest_arrival(n: int, edges: list[list[int]], periods: list[int], src: int, des: int) -> int:
    # Wrong on purpose: plain shortest path, the periods are never used.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    inf = float("inf")
    best = [inf] * n
    best[src] = 0
    heap = [(0, src)]
    while heap:
        t, u = heapq.heappop(heap)
        if t > best[u]:
            continue
        for v, w in adj[u]:
            arrive = t + w
            if arrive < best[v]:
                best[v] = arrive
                heapq.heappush(heap, (arrive, v))
    return best[des] if best[des] < inf else -1
