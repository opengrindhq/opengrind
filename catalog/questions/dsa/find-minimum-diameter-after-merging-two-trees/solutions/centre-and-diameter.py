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


def minimum_diameter_after_merge(edges1: list[list[int]], edges2: list[list[int]]) -> int:
    d1 = _diameter(edges1)
    d2 = _diameter(edges2)
    # The best join point in a tree is its centre, which is half its diameter rounded up.
    return max(d1, d2, (d1 + 1) // 2 + (d2 + 1) // 2 + 1)
