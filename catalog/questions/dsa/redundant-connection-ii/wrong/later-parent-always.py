def find_redundant_directed_connection(edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: when a node has two parent edges, always drop the later one, even if a loop remains.
    n = len(edges)
    parent_of = [0] * (n + 1)
    second = None
    for u, v in edges:
        if parent_of[v]:
            second = [u, v]
        else:
            parent_of[v] = u
    if second is not None:
        return second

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
    return []
