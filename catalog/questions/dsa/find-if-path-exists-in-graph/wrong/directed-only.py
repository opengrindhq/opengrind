def valid_path(n, edges, source, destination):
    # Wrong on purpose: each edge can only be followed from its first vertex to its second.
    neighbours = [[] for _ in range(n)]
    for u, v in edges:
        neighbours[u].append(v)
    seen = [False] * n
    seen[source] = True
    pending = [source]
    while pending:
        vertex = pending.pop()
        for nxt in neighbours[vertex]:
            if not seen[nxt]:
                seen[nxt] = True
                pending.append(nxt)
    return seen[destination]
