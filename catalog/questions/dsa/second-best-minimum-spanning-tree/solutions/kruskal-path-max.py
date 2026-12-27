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
        for y, weight in tree[x]:
            if not seen[y]:
                seen[y] = True
                up[y] = x
                pw[y] = weight
                depth[y] = depth[x] + 1
                stack.append(y)
    best = -1
    for a, b, added in non_tree:
        p, q = a, b
        heaviest = -1
        lighter = -1
        while p != q:
            if depth[p] < depth[q]:
                p, q = q, p
            climber = p
            passed = pw[climber]
            if passed > heaviest:
                lighter = heaviest
                heaviest = passed
            elif lighter < passed < heaviest:
                lighter = passed
            p = up[climber]
        dropped = heaviest if heaviest < added else lighter
        if dropped >= 0:
            price = added - dropped
            if best < 0 or price < best:
                best = price
    return -1 if best < 0 else mst + best
