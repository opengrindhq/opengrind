import heapq


def minimax_path(n: int, edges: list[list[int]], source: int, destination: int) -> list[int]:
    uf = list(range(n))

    def root(x):
        while uf[x] != x:
            uf[x] = uf[uf[x]]
            x = uf[x]
        return x

    bottleneck = -1
    for u, v, w in sorted(edges, key=lambda e: e[2]):
        ru, rv = root(u), root(v)
        if ru != rv:
            uf[ru] = rv
        if root(source) == root(destination):
            bottleneck = w
            break
    if bottleneck < 0:
        return []
    graph = [[] for _ in range(n)]
    for u, v, w in edges:
        if w <= bottleneck:
            graph[u].append((v, w))
            graph[v].append((u, w))
    dist = [-1] * n
    parent = [-1] * n
    dist[source] = 0
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        if d != dist[u]:
            continue
        for v, w in graph[u]:
            if dist[v] < 0 or d + w < dist[v]:
                dist[v] = d + w
                parent[v] = u
                heapq.heappush(heap, (dist[v], v))
    path = []
    v = destination
    while v != -1:
        path.append(v)
        v = parent[v]
    path.reverse()
    return [bottleneck, dist[destination]] + path
