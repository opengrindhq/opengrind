def eventual_safe_nodes(graph):
    # Wrong on purpose: an arrow to a node that was already seen is taken as a loop.
    n = len(graph)
    seen = [False] * n
    unsafe = [False] * n

    def walk(u):
        seen[u] = True
        for v in graph[u]:
            if seen[v]:
                unsafe[u] = True
            else:
                walk(v)
                if unsafe[v]:
                    unsafe[u] = True

    for i in range(n):
        if not seen[i]:
            walk(i)
    return [i for i in range(n) if not unsafe[i]]
