def _neighbours(edges: list[list[int]]) -> list[list[int]]:
    adj = [[] for _ in range(len(edges) + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    return adj


def _diameter(adj: list[list[int]]) -> int:
    def farthest(src: int) -> tuple[int, int]:
        dist = [-1] * len(adj)
        dist[src] = 0
        order = [src]
        for u in order:
            for v in adj[u]:
                if dist[v] < 0:
                    dist[v] = dist[u] + 1
                    order.append(v)
        far = order[-1]  # nodes join nearest first, so the last one is a farthest
        return far, dist[far]

    end, _ = farthest(0)
    _, d = farthest(end)
    return d


def _reaches(adj: list[list[int]]) -> list[int]:
    n = len(adj)
    reaches = []
    for src in range(n):
        dist = [-1] * n
        dist[src] = 0
        order = [src]
        for u in order:
            for v in adj[u]:
                if dist[v] < 0:
                    dist[v] = dist[u] + 1
                    order.append(v)
        far = order[-1]
        reach = dist[far]  # how far the farthest node is from src
        reaches.append(reach)
    return reaches


def minimum_diameter_after_merge(edges1: list[list[int]], edges2: list[list[int]]) -> int:
    adj1, adj2 = _neighbours(edges1), _neighbours(edges2)
    d1, d2 = _diameter(adj1), _diameter(adj2)
    reach1 = min(_reaches(adj1))
    reach2 = min(_reaches(adj2))
    across = reach1 + 1 + reach2
    return max(d1, d2, across)
