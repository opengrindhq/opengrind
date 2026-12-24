def find_redundant_directed_connection(edges: list[list[int]]) -> list[int]:
    n = len(edges)
    parent_of = [0] * (n + 1)
    first = None
    second = None
    for u, v in edges:
        if parent_of[v]:
            # v has two parent edges: the earlier one and this one.
            first = [parent_of[v], v]
            second = [u, v]
        else:
            parent_of[v] = u

    group = list(range(n + 1))

    def find(x: int) -> int:
        while group[x] != x:
            group[x] = group[group[x]]
            x = group[x]
        return x

    for u, v in edges:
        skipped = second is not None and [u, v] == second
        if skipped:
            continue
        root_u, root_v = find(u), find(v)
        if root_u == root_v:
            # A loop. If some node had two parents, the loop must go through the earlier of its two edges.
            return first if first is not None else [u, v]
        group[root_v] = root_u
    return second
