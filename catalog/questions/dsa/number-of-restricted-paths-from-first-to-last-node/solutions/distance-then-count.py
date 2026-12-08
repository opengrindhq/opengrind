import heapq

MOD = 10**9 + 7


def count_restricted_paths(n: int, edges: list[list[int]]) -> int:
    graph = [[] for _ in range(n + 1)]
    for u, v, w in edges:
        graph[u].append((v, w))
        graph[v].append((u, w))

    # Shortest weighted distance from every node to node n.
    dist = [float("inf")] * (n + 1)
    dist[n] = 0
    heap = [(0, n)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, w in graph[u]:
            if d + w < dist[v]:
                dist[v] = d + w
                heapq.heappush(heap, (dist[v], v))

    # Nodes nearest to node n are finished first, so every neighbour that is strictly nearer is ready.
    ways = [0] * (n + 1)
    ways[n] = 1
    for u in sorted(range(1, n + 1), key=lambda x: dist[x]):
        if u == n:
            continue
        for v, _ in graph[u]:
            if dist[v] < dist[u]:
                ways[u] += ways[v]
        ways[u] %= MOD
    return ways[1]
