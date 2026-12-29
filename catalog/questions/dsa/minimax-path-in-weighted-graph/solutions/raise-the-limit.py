def min_max_path(n: int, edges: list[list[int]], source: int, target: int) -> int:
    ordered = sorted(edges, key=lambda e: e[2])
    for k in range(len(ordered)):
        a, b, limit = ordered[k]
        # Search again from the source, over the edges up to this one in weight order.
        neighbours = [[] for _ in range(n)]
        for u, v, _ in ordered[: k + 1]:
            neighbours[u].append(v)
            neighbours[v].append(u)
        seen = [False] * n
        seen[source] = True
        queue = [source]
        for u in queue:
            for v in neighbours[u]:
                if not seen[v]:
                    seen[v] = True
                    queue.append(v)
        if seen[target]:
            return limit
    return -1
