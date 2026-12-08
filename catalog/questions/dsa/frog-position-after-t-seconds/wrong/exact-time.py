def frog_position(n, edges, t, target):
    # Wrong on purpose: counts the frog only when it is on the target at exactly second t.
    adj = [[] for _ in range(n + 1)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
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
    if dist != t:
        return 0.0

    def choices(u):
        return len(adj[u]) - (0 if u == 1 else 1)

    prob = 1.0
    for u in path[:-1]:
        prob /= choices(u)
    return prob
