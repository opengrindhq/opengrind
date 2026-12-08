def second_best_mst(n, edges):
    # Wrong on purpose: a swap that costs nothing is kept, so an equal-cost tree is returned as the answer.
    order = sorted(range(len(edges)), key=lambda i: edges[i][2])
    parent = list(range(n))
    mst = 0
    tree = [[] for _ in range(n)]
    non_tree = []
    for i in order:
        u, v, w = edges[i]
        ru, rv = u, v
        while parent[ru] != ru:
            ru = parent[ru]
        while parent[rv] != rv:
            rv = parent[rv]
        if ru != rv:
            parent[ru] = rv
            mst += w
            tree[u].append((v, w))
            tree[v].append((u, w))
        else:
            non_tree.append((u, v, w))
    up = [-1] * n
    pw = [0] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    stack = [0]
    while stack:
        x = stack.pop()
        for y, w in tree[x]:
            if not seen[y]:
                seen[y] = True
                up[y] = x
                pw[y] = w
                depth[y] = depth[x] + 1
                stack.append(y)
    best = -1
    for u, v, w in non_tree:
        biggest = 0
        while u != v:
            if depth[u] < depth[v]:
                u, v = v, u
            biggest = max(biggest, pw[u])
            u = up[u]
        delta = w - biggest
        if best < 0 or delta < best:
            best = delta
    return -1 if best < 0 else mst + best
