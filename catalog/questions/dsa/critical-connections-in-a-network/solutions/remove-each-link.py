def critical_connections(n, connections):
    result = []
    for index, (a, b) in enumerate(connections):
        # Build the network without this one link.
        graph = [[] for _ in range(n)]
        for other, (x, y) in enumerate(connections):
            if other != index:
                graph[x].append(y)
                graph[y].append(x)
        # Search from server 0; if some server is never reached, this link is critical.
        seen = [False] * n
        seen[0] = True
        stack = [0]
        while stack:
            u = stack.pop()
            for v in graph[u]:
                if not seen[v]:
                    seen[v] = True
                    stack.append(v)
        if not all(seen):
            result.append([a, b])
    return result
