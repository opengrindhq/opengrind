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
        far = order[-1]  # nodes join nearest first, so the last one is a farthest
        away = dist[far]
        return far, away

    end, _ = farthest(0)
    _, d = farthest(end)
    return d


def minimum_diameter_after_merge(edges1: list[list[int]], edges2: list[list[int]]) -> int:
    d1 = _diameter(edges1)
    d2 = _diameter(edges2)
    # A centre of a tree is half its diameter, rounded up, from its farthest node.
    reach1 = (d1 + 1) // 2
    reach2 = (d2 + 1) // 2
    across = reach1 + 1 + reach2
    return max(d1, d2, across)
