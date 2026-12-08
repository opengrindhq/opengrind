def is_bipartite(graph: list[list[int]]) -> bool:
    # Wrong on purpose: assumes the node numbers already give the split, even numbers on one side and odd on the other.
    return all((u + v) % 2 == 1 for u in range(len(graph)) for v in graph[u])
