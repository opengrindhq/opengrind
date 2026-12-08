def all_paths_lead_to_destination(n, edges, source, destination):
    # Wrong on purpose: only checks that the destination can be reached from the source.
    graph = [[] for _ in range(n)]
    for a, b in edges:
        graph[a].append(b)
    seen = {source}
    stack = [source]
    while stack:
        node = stack.pop()
        if node == destination:
            return True
        for nxt in graph[node]:
            if nxt not in seen:
                seen.add(nxt)
                stack.append(nxt)
    return False
