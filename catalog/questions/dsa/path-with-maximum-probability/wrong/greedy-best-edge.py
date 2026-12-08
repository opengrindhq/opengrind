def max_probability(n: int, edges: list[list[int]], succ_prob: list[float], start_node: int, end_node: int) -> float:
    # Wrong on purpose: always takes the single most likely link out of the current node.
    graph = [[] for _ in range(n)]
    for (a, b), p in zip(edges, succ_prob):
        graph[a].append((b, p))
        graph[b].append((a, p))
    node, chance = start_node, 1.0
    visited = {start_node}
    while node != end_node:
        options = [(p, nxt) for nxt, p in graph[node] if nxt not in visited]
        if not options:
            return 0.0
        p, node = max(options)
        visited.add(node)
        chance *= p
    return chance
