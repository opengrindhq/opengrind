import heapq


def earliest_arrival(n: int, channels: list[list[int]], source: int, dest: int) -> int:
    adj = [[] for _ in range(n)]
    for a, b, t in channels:
        adj[a].append((b, t))
        adj[b].append((a, t))
    arrive = [10 ** 18] * n
    arrive[source] = 0
    heap = [(0, source)]
    while heap:
        time, u = heapq.heappop(heap)
        if time > arrive[u]:
            continue
        if u == dest:
            return time
        for v, t in adj[u]:
            when = max(time, t)
            if when < arrive[v]:
                arrive[v] = when
                heapq.heappush(heap, (when, v))
    return -1
