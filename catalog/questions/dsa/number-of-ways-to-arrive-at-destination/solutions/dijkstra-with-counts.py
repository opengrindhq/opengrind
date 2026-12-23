import heapq

MOD = 10**9 + 7


def count_paths(n: int, roads: list[list[int]]) -> int:
    adj: list[list[tuple[int, int]]] = [[] for _ in range(n)]
    for u, v, t in roads:
        adj[u].append((v, t))
        adj[v].append((u, t))

    INF = float("inf")
    dist = [INF] * n
    ways = [0] * n
    dist[0] = 0
    ways[0] = 1
    heap = [(0, 0)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            # Out of date: a quicker time for u was already handled.
            continue
        for v, t in adj[u]:
            arrival = d + t
            if arrival < dist[v]:
                # A strictly quicker way replaces the old count.
                dist[v] = arrival
                ways[v] = ways[u]
                heapq.heappush(heap, (arrival, v))
            elif arrival == dist[v]:
                # An equally quick way adds to the count.
                ways[v] = (ways[v] + ways[u]) % MOD
    return ways[n - 1]
