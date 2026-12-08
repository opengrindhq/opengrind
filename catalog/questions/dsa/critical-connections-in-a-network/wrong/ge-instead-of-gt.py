def critical_connections(n, connections):
    # Wrong on purpose: >= where > belongs, so a link that closes a loop back to the start counts as critical.
    graph = [[] for _ in range(n)]
    for a, b in connections:
        graph[a].append(b)
        graph[b].append(a)
    disc = [-1] * n
    low = [0] * n
    bridges = []
    clock = [0]

    def visit(u, parent):
        disc[u] = low[u] = clock[0]
        clock[0] += 1
        for v in graph[u]:
            if v == parent:
                continue
            if disc[v] == -1:
                visit(v, u)
                low[u] = min(low[u], low[v])
                if low[v] >= disc[u]:
                    bridges.append([u, v])
            else:
                low[u] = min(low[u], disc[v])

    visit(0, -1)
    return bridges
