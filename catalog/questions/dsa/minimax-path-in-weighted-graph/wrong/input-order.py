def min_max_path(n: int, edges: list[list[int]], source: int, target: int) -> int:
    # Wrong on purpose: join groups in the order the edges are listed, not by weight.
    parent = list(range(n))

    def root(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    heaviest = 0
    for a, b, w in edges:
        heaviest = max(heaviest, w)
        root_a, root_b = root(a), root(b)
        if root_a != root_b:
            parent[root_a] = root_b
        root_source, root_target = root(source), root(target)
        if root_source == root_target:
            return heaviest
    return -1
