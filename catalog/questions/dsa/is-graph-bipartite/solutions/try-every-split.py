def is_bipartite(graph: list[list[int]]) -> bool:
    n = len(graph)
    splits = 1 << n
    # Bit i of the mask says which group node i is in; try every assignment of the groups.
    for mask in range(splits):
        group = [(mask >> i) & 1 for i in range(n)]
        # The first link found with both ends in one group, if there is one.
        clash = next(([u, v] for u in range(n) for v in graph[u] if group[u] == group[v]), None)
        if clash is None:
            return True
    return False
