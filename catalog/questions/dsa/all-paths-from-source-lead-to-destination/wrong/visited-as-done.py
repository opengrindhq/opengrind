def all_paths_lead_to_destination(n, edges, source, destination):
    # Wrong on purpose: a node seen once counts as finished, even while the walk is still on it.
    graph = [[] for _ in range(n)]
    for a, b in edges:
        graph[a].append(b)
    seen = set()

    def ok(node):
        if node in seen:
            return True
        seen.add(node)
        if not graph[node]:
            return node == destination
        if node == destination:
            return False
        return all(ok(nxt) for nxt in graph[node])

    return ok(source)
