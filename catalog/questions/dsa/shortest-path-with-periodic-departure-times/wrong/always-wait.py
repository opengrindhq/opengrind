import heapq


def earliest_arrival(n: int, edges: list[list[int]], periods: list[int], src: int, des: int) -> int:
    # Wrong on purpose: always waits a full period, even when the arrival is already on a multiple.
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
        if u == des:
            return t
        p = periods[u]
        leave = t if u == src else t + p - t % p
        for v, w in adj[u]:
            arrive = leave + w
            if arrive < best[v]:
                best[v] = arrive
                heapq.heappush(heap, (arrive, v))
    return -1
