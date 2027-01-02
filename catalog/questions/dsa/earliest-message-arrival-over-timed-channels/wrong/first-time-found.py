import heapq


def earliest_arrival(n: int, channels: list[list[int]], source: int, dest: int) -> int:
    # Wrong on purpose: returns as soon as the destination gets a time, before any better one is found.
    adj = [[] for _ in range(n)]
    for a, b, t in channels:
        adj[a].append((b, t))
        adj[b].append((a, t))
    inf = float("inf")
    arrive = [inf] * n
    arrive[source] = 0
    heap = [(0, source)]
    if source == dest:
        return 0
    while heap:
        time, u = heapq.heappop(heap)
        if time > arrive[u]:
            continue
        for v, t in adj[u]:
            when = max(time, t)
            if when < arrive[v]:
                arrive[v] = when
                if v == dest:
                    return when
                heapq.heappush(heap, (when, v))
    return -1
