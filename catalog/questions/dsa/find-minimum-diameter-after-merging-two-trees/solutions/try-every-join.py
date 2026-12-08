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
    n = len(edges1) + 1
    shifted = [[a + n, b + n] for a, b in edges2]
    best = None
    for u in range(n):
        for v in range(len(edges2) + 1):
            merged = edges1 + shifted + [[u, n + v]]
            d = _diameter(merged)
            if best is None or d < best:
                best = d
    return best
