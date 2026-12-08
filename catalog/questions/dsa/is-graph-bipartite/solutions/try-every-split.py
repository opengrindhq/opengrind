def is_bipartite(graph: list[list[int]]) -> bool:
    n = len(graph)
    # Bit i of the mask says which group node i is in; try every assignment of the groups.
    for mask in range(1 << n):
        group = [(mask >> i) & 1 for i in range(n)]
        if all(group[u] != group[v] for u in range(n) for v in graph[u]):
            return True
    return False
