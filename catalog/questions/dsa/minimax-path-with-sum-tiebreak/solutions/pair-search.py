import heapq


def minimax_path(n: int, edges: list[list[int]], source: int, destination: int) -> list[int]:
    # First pass: add edges, lightest first, until source and destination are joined.
    uf = list(range(n))

    def root(x):
        while uf[x] != x:
            uf[x] = uf[uf[x]]
            x = uf[x]
        return x

    by_weight = sorted(edges, key=lambda e: e[2])
    bottleneck = -1
    for a, b, weight in by_weight:
        ra, rb = root(a), root(b)
        if ra != rb:
            uf[ra] = rb
        if root(source) == root(destination):
            bottleneck = weight
            break
    if bottleneck < 0:
        return []

    # Second pass: the smallest total, using only edges no heavier than the bottleneck.
    graph = [[] for _ in range(n)]
    for i, j, cost in edges:
        if cost <= bottleneck:
            graph[i].append((j, cost))
            graph[j].append((i, cost))
    dist = [-1] * n
    parent = [-1] * n
    dist[source] = 0
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        if d != dist[u]:
            continue
        for v, w in graph[u]:
            reached = d + w
            if dist[v] < 0 or reached < dist[v]:
                dist[v] = reached
                parent[v] = u
                heapq.heappush(heap, (reached, v))

    path = []
    node = destination
    while node != -1:
        path.append(node)
        node = parent[node]
    path.reverse()
    return [bottleneck, dist[destination]] + path
