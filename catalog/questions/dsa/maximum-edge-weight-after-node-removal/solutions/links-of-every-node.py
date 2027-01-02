def max_edge_after_removal(node_count: int, from_nodes: list[int], to_nodes: list[int], weights: list[int], removed: int) -> int:
    links = [[] for _ in range(node_count)]  # links[a] holds (b, w) for every edge a - b
    for u, v, w in zip(from_nodes, to_nodes, weights):
        links[u].append((v, w))
        links[v].append((u, w))

    best = 0
    for node in range(node_count):
        if node == removed:
            continue
        for other, w in links[node]:
            if other != removed:
                best = max(best, w)
    return best
