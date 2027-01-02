import heapq


def earliest_arrival(n: int, channels: list[list[int]], source: int, dest: int) -> int:
    # Wrong on purpose: a channel's start time is taken as the arrival, ignoring when the message got here.
    adj = [[] for _ in range(n)]
    for a, b, t in channels:
        adj[a].append((b, t))
        adj[b].append((a, t))
    inf = float("inf")
    arrive = [inf] * n
    arrive[source] = 0
    heap = [(0, source)]
    while heap:
        time, u = heapq.heappop(heap)
        if time > arrive[u]:
            continue
        if u == dest:
            return time
        for v, t in adj[u]:
            if t < arrive[v]:
                arrive[v] = t
                heapq.heappush(heap, (t, v))
    return -1
