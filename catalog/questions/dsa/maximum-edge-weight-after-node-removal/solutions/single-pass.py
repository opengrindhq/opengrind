def max_edge_after_removal(node_count: int, from_nodes: list[int], to_nodes: list[int], weights: list[int], removed: int) -> int:
    best = 0
    for u, v, w in zip(from_nodes, to_nodes, weights):
        if u != removed and v != removed:
            best = max(best, w)
    return best
