def smallest_max_indegree_node(edges: list[list[str]]) -> str:
    count: dict[str, int] = {}
    for source, target in edges:
        count[target] = count.get(target, 0) + 1  # only the end of the edge counts
    top = max(count.values())
    best = None
    for node, c in count.items():
        if c == top and (best is None or node < best):
            best = node
    return best
