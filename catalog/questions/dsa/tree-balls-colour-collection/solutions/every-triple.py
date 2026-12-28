def collect_balls(colours: str, edges: list[list[int]], start: int, finish: int) -> int:
    n = len(colours)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Root the tree at finish: parent[v] is the next step towards finish.
    parent = [-1] * n
    order = [finish]
    for v in order:
        for w in adj[v]:
            if w != parent[v]:
                parent[w] = v
                order.append(w)

    on_route = [False] * n
    v = start
    while v != -1:
        on_route[v] = True
        v = parent[v]
    route = sum(on_route) - 1

    # detour[v]: the nodes from v up to the route, the route's own node left out.
    detour = [set() for _ in range(n)]
    for v in order:
        if not on_route[v]:
            detour[v] = detour[parent[v]] | {v}

    reds = [v for v in range(n) if colours[v] == 'R']
    greens = [v for v in range(n) if colours[v] == 'G']
    blues = [v for v in range(n) if colours[v] == 'B']
    best = float('inf')
    for red in reds:
        for green in greens:
            for blue in blues:
                aside = detour[red] | detour[green] | detour[blue]
                side = len(aside)  # one side edge above each of these nodes
                walk = route + 2 * side
                best = min(best, walk)

    if best == float('inf'):
        return -1
    return best + 3
