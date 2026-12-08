def smallest_max_indegree_node(edges: list[list[str]]) -> str:
    # Wrong on purpose: keeps whichever node first reached the top count.
    count: dict[str, int] = {}
    best, best_count = "", 0
    for _, target in edges:
        count[target] = count.get(target, 0) + 1
        if count[target] > best_count:
            best, best_count = target, count[target]
    return best
