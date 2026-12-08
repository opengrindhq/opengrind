def smallest_max_indegree_node(edges: list[list[str]]) -> str:
    count: dict[str, int] = {}
    for _, target in edges:
        count[target] = count.get(target, 0) + 1
    top = max(count.values())
    return min(node for node, c in count.items() if c == top)
