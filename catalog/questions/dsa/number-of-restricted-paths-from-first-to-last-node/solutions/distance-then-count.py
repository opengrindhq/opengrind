import heapq

MOD = 10**9 + 7


def count_restricted_paths(n: int, edges: list[list[int]]) -> int:
    INF = float("inf")
    graph = [[] for _ in range(n + 1)]
    for a, b, weight in edges:
        graph[a].append((b, weight))
        graph[b].append((a, weight))

    # Shortest weighted distance from every node to node n.
    dist = [INF] * (n + 1)
    dist[n] = 0
    heap = [(0, n)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            # Out of date: a shorter distance for u was already handled.
            continue
        for v, w in graph[u]:
            through = d + w
            if through < dist[v]:
                dist[v] = through
                heapq.heappush(heap, (through, v))

    # Nodes nearest to node n are finished first, so every neighbour that is strictly nearer is ready.
    order = sorted(range(1, n + 1), key=lambda x: dist[x])
    ways = [0] * (n + 1)
    ways[n] = 1
    for node in order:
        for nxt, _ in graph[node]:
            if dist[nxt] < dist[node]:
                ways[node] = (ways[node] + ways[nxt]) % MOD
    return ways[1]
