def topological_order(adj: list[list[int]]) -> list[int]:
    return sorted(range(len(adj)), key=lambda u: -len(adj[u]))
