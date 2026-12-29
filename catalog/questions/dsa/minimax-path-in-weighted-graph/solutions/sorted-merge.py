def min_max_path(n: int, edges: list[list[int]], source: int, target: int) -> int:
    parent = list(range(n))

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    ordered = sorted(edges, key=lambda e: e[2])
    for a, b, w in ordered:
        root_a, root_b = root(a), root(b)
        if root_a != root_b:
            parent[root_a] = root_b
        root_source, root_target = root(source), root(target)
        if root_source == root_target:
            return w
    return -1
