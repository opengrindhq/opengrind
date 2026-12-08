def max_edge_after_removal(node_count: int, from_nodes: list[int], to_nodes: list[int], weights: list[int], removed: int) -> int:
    # Wrong on purpose: only the first end of each edge is checked against the removed node.
    best = 0
    for u, _, w in zip(from_nodes, to_nodes, weights):
        if u != removed:
            best = max(best, w)
    return best
