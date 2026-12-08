def valid_path(n, edges, source, destination):
    reached = [False] * n
    reached[source] = True
    changed = True
    while changed:
        changed = False
        for u, v in edges:
            if reached[u] != reached[v]:
                reached[u] = True
                reached[v] = True
                changed = True
    return reached[destination]
