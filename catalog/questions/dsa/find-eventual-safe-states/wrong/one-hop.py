def eventual_safe_nodes(graph):
    # Wrong on purpose: a node counts as safe only when every arrow out of it leads straight to a dead end.
    return [u for u in range(len(graph)) if all(len(graph[v]) == 0 for v in graph[u])]
