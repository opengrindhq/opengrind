def second_best_mst(n: int, edges: list[list[int]]) -> int:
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
        top1 = -1
        top2 = -1
        while u != v:
            if depth[u] < depth[v]:
                u, v = v, u
            x = pw[u]
            if x > top1:
                top2 = top1
                top1 = x
            elif top2 < x < top1:
                top2 = x
            u = up[u]
        drop = top1 if top1 < w else top2
        if drop >= 0 and (best < 0 or w - drop < best):
            best = w - drop
    return -1 if best < 0 else mst + best
