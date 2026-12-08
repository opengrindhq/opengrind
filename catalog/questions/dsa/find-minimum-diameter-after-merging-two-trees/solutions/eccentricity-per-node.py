def _diameter(edges: list[list[int]]) -> int:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def farthest(src: int) -> tuple[int, int]:
        dist = [-1] * n
        dist[src] = 0
        order = [src]
        for u in order:
            for v in adj[u]:
                if dist[v] < 0:
                    dist[v] = dist[u] + 1
                    order.append(v)
        far = order[-1]
        return far, dist[far]

    a, _ = farthest(0)
    _, d = farthest(a)
    return d


def _eccentricities(edges: list[list[int]]) -> list[int]:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    result = []
    for s in range(n):
        dist = [-1] * n
        dist[s] = 0
        order = [s]
        for u in order:
            for v in adj[u]:
                if dist[v] < 0:
                    dist[v] = dist[u] + 1
                    order.append(v)
        result.append(dist[order[-1]])
    return result


def minimum_diameter_after_merge(edges1: list[list[int]], edges2: list[list[int]]) -> int:
    d1 = _diameter(edges1)
    d2 = _diameter(edges2)
    e1 = min(_eccentricities(edges1))
    e2 = min(_eccentricities(edges2))
    return max(d1, d2, e1 + 1 + e2)
