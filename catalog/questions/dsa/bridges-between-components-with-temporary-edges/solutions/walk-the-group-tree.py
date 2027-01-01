def max_bridges_on_path(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Depth-first walk from node 0. enter: when each node is reached. low: the earliest node its part can get back to.
    enter = [-1] * n
    low = [0] * n
    parent = [-1] * n
    next_edge = [0] * n
    order = [0]
    enter[0] = 0
    dfs = [0]
    while dfs:
        v = dfs[-1]
        if next_edge[v] < len(adj[v]):
            to = adj[v][next_edge[v]]
            next_edge[v] += 1
            if to == parent[v]:
                continue
            if enter[to] == -1:
                parent[to] = v
                enter[to] = low[to] = len(order)
                dfs.append(to)
                order.append(to)
            else:
                low[v] = min(low[v], enter[to])
        else:
            dfs.pop()
            if parent[v] != -1:
                low[parent[v]] = min(low[parent[v]], low[v])

    # A node entered by a bridge starts a new group. Any other node joins the group of the node above it.
    # A group is named by its first node. up: the group above it. depth: how many bridges lie between it and the root.
    group = [-1] * n
    group[0] = 0
    up = [0] * n
    depth = [0] * n
    for v in order[1:]:
        above = parent[v]
        if low[v] > enter[above]:
            group[v] = v
            up[v] = group[above]
            depth[v] = depth[up[v]] + 1
        else:
            group[v] = group[above]

    def climb(x: int, y: int) -> list[list[int]]:
        # The bridges between groups x and y, each as its lower and upper group.
        route = []
        while x != y:
            if depth[x] < depth[y]:
                x, y = y, x
            route.append([x, up[x]])
            x = up[x]
        return route

    closed_by = [-1] * n
    answers = []
    for i, (A, B, C, D) in enumerate(queries):
        closed = climb(group[A], group[B])
        for lower, _ in closed:
            closed_by[lower] = i
        route = climb(group[C], group[D])
        kept = [bridge for bridge in route if closed_by[bridge[0]] != i]
        answers.append(len(kept))
    return answers
