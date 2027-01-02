def smallest_max_indegree_node(edges: list[list[str]]) -> str:
    best, best_count = "", 0
    for _, target in edges:
        indegree = 0
        for _, end in edges:  # read every edge again, just for this target
            if end == target:
                indegree += 1
        if indegree > best_count or (indegree == best_count and target < best):
            best, best_count = target, indegree
    return best
