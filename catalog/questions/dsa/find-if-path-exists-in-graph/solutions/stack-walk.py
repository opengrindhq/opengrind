def valid_path(n, edges, source, destination):
    neighbours = [[] for _ in range(n)]
    for u, v in edges:
        neighbours[u].append(v)
        neighbours[v].append(u)
    seen = [False] * n
    seen[source] = True
    pending = [source]
    while pending:
        vertex = pending.pop()
        if vertex == destination:
            return True
        for nxt in neighbours[vertex]:
            if not seen[nxt]:
                seen[nxt] = True
                pending.append(nxt)
    return False
