def critical_connections(n, connections):
    result = []
    for index, (a, b) in enumerate(connections):
        # Build the network without this one link.
        graph = [[] for _ in range(n)]
        for x, y in connections[:index] + connections[index + 1:]:
            graph[x].append(y)
            graph[y].append(x)
        # Search from server 0; if some server is never reached, this link is critical.
        reached = {0}
        stack = [0]
        while stack:
            u = stack.pop()
            fresh = [v for v in graph[u] if v not in reached]
            reached.update(fresh)
            stack.extend(fresh)
        if len(reached) < n:
            result.append([a, b])
    return result
