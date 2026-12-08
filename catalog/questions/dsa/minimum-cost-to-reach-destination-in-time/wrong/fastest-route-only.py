import heapq


def min_cost(max_time: int, edges: list[list[int]], passing_fees: list[int]) -> int:
    # Wrong on purpose: follow only the fastest route and pay the tolls on that route.
    n = len(passing_fees)
    adj = [[] for _ in range(n)]
    for x, y, t in edges:
        adj[x].append((y, t))
        adj[y].append((x, t))
    dist = [float("inf")] * n
    toll = [0] * n
    dist[0] = 0
    toll[0] = passing_fees[0]
    heap = [(0, 0)]
    while heap:
        d, city = heapq.heappop(heap)
        if d > dist[city]:
            continue
        for nxt, t in adj[city]:
            if d + t < dist[nxt]:
                dist[nxt] = d + t
                toll[nxt] = toll[city] + passing_fees[nxt]
                heapq.heappush(heap, (dist[nxt], nxt))
    if dist[n - 1] > max_time:
        return -1
    return toll[n - 1]
