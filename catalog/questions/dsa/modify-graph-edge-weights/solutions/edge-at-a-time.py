import heapq

LIMIT = 2_000_000_000


def modified_graph_edges(n, edges, source, destination, target):
    adj = [[] for _ in range(n)]
    for i, (a, b, _) in enumerate(edges):
        adj[a].append((b, i))
        adj[b].append((a, i))
    unknown = [i for i, e in enumerate(edges) if e[2] == -1]

    def dist_from(w, start, skip=-1):
        inf = 1 << 62
        dist = [inf] * n
        dist[start] = 0
        heap = [(0, start)]
        while heap:
            d, u = heapq.heappop(heap)
            if d > dist[u]:
                continue
            for v, i in adj[u]:
                if i != skip and d + w[i] < dist[v]:
                    dist[v] = d + w[i]
                    heapq.heappush(heap, (dist[v], v))
        return dist

    def weights_with(k):
        # The first k unknown edges get weight 1; the rest get the largest allowed weight.
        w = [e[2] for e in edges]
        for j, i in enumerate(unknown):
            w[i] = 1 if j < k else LIMIT
        return w

    def to_output(w):
        return [[a, b, w[i]] for i, (a, b, _) in enumerate(edges)]

    m = len(unknown)
    top = dist_from(weights_with(0), source)[destination]
    if top < target:
        return []
    if top == target:
        return to_output(weights_with(0))
    if dist_from(weights_with(m), source)[destination] > target:
        return []

    # The distance only falls as unknown edges drop to 1, so try them in turn.
    k = 1
    while dist_from(weights_with(k), source)[destination] > target:
        k += 1

    w = weights_with(k - 1)
    e = unknown[k - 1]
    u, v = edges[e][0], edges[e][1]
    ds = dist_from(w, source, e)
    dt = dist_from(w, destination, e)
    w[e] = target - min(ds[u] + dt[v], ds[v] + dt[u])
    return to_output(w)
