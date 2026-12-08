def has_cycle(adj: list[list[int]]) -> bool:
    edges = sum(len(neighbours) for neighbours in adj) // 2
    return edges >= len(adj)
