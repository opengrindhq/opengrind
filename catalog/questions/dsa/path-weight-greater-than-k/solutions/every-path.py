def has_long_path(n: int, edges: list[list[int]], s: int, k: int) -> bool:
    weight = [[-1] * n for _ in range(n)]
    for a, b, c in edges:
        weight[a][b] = c
        weight[b][a] = c
    on_path = [False] * n

    # The path stands at v and is `total` long. A vertex is marked while the path uses it, then freed.
    def walk(v: int, total: int) -> bool:
        if total > k:
            return True
        on_path[v] = True
        for u in range(n):
            if weight[v][u] < 0 or on_path[u]:
                continue
            length = weight[v][u]
            if walk(u, total + length):
                return True
        on_path[v] = False
        return False

    return walk(s, 0)
