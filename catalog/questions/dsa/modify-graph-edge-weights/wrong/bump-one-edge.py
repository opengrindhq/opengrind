import heapq


def modified_graph_edges(n, edges, source, destination, target):
    # Wrong on purpose: unknown edges start at 1, then all the spare length goes onto one unknown edge of the
    # shortest route, without checking whether another route becomes shorter.
    w = [e[2] if e[2] != -1 else 1 for e in edges]
    adj = [[] for _ in range(n)]
    for i, (a, b, _) in enumerate(edges):
        adj[a].append((b, i))
        adj[b].append((a, i))

    inf = 10 ** 18
    dist = [inf] * n
    prev = [None] * n
    dist[source] = 0
    heap = [(0, source)]
    while heap:
        d, u = heapq.heappop(heap)
        if d > dist[u]:
            continue
        for v, i in adj[u]:
            if d + w[i] < dist[v]:
                dist[v] = d + w[i]
                prev[v] = (u, i)
                heapq.heappush(heap, (dist[v], v))

    d = dist[destination]
    if d > target:
        return []
    chosen = None
    node = destination
    while node != source:
        u, i = prev[node]
        if edges[i][2] == -1:
            chosen = i
            break
        node = u
    if chosen is None:
        return [[a, b, w[i]] for i, (a, b, _) in enumerate(edges)] if d == target else []
    w[chosen] += target - d
    return [[a, b, w[i]] for i, (a, b, _) in enumerate(edges)]
