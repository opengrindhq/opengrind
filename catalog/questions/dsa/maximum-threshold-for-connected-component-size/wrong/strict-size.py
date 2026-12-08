def max_threshold(sizes: list[int], edges: list[list[int]], k: int) -> int:
    # Wrong on purpose: a group counts only when it has more than K cities.
    n = len(sizes)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    parent = list(range(n))
    group = [1] * n
    added = [False] * n

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for v in sorted(range(n), key=lambda i: -sizes[i]):
        added[v] = True
        for w in adj[v]:
            if not added[w]:
                continue
            a, b = find(v), find(w)
            if a == b:
                continue
            if group[a] < group[b]:
                a, b = b, a
            parent[b] = a
            group[a] += group[b]
        if group[find(v)] > k:
            return sizes[v]
    return -1
