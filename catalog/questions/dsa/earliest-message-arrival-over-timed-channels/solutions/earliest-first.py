import heapq


def earliest_arrival(n: int, channels: list[list[int]], source: int, dest: int) -> int:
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
        if time > arrive[u]:  # an old entry: u was reached earlier since
            continue
        if u == dest:
            return time
        for v, t in adj[u]:
            when = max(time, t)  # wait if the channel isn't open yet
            if when < arrive[v]:
                arrive[v] = when
                heapq.heappush(heap, (when, v))
    return -1
