def frog_position(n, edges, t, target):
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Root the tree at vertex 1 and record each vertex's parent.
    parent = [-1] * (n + 1)
    seen = [False] * (n + 1)
    seen[1] = True
    todo = [1]
    while todo:
        v = todo.pop()
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                todo.append(w)
    path = []
    v = target
    while v != -1:
        path.append(v)
        v = parent[v]
    path.reverse()
    dist = len(path) - 1
    if dist > t:
        return 0.0

    def choices(u):
        # Unvisited neighbours of u: every neighbour except the parent, and vertex 1 has no parent.
        return len(adj[u]) - (0 if u == 1 else 1)

    # The frog can only reach path[second] at that second.
    prob = 1.0
    for second in range(1, dist + 1):
        u = path[second - 1]
        ways = choices(u)
        prob /= ways
    onward = choices(target)
    spare = t - dist
    if spare == 0 or onward == 0:
        return prob
    return 0.0
