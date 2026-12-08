def find_redundant_directed_connection(edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: return the first edge that closes a loop, and ignore nodes with two parents.
    n = len(edges)
    group = list(range(n + 1))

    def find(x: int) -> int:
        while group[x] != x:
            group[x] = group[group[x]]
            x = group[x]
        return x

    for u, v in edges:
        root_u, root_v = find(u), find(v)
        if root_u == root_v:
            return [u, v]
        group[root_v] = root_u
    return edges[-1]
