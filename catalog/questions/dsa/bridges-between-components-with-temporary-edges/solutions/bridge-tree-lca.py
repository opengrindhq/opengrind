def max_bridges_on_path(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Depth-first search from node 0. A tree edge is a bridge when nothing below its child reaches above it.
    tin = [-1] * n
    low = [0] * n
    parent = [-1] * n
    next_edge = [0] * n
    order = [0]
    tin[0] = low[0] = 0
    timer = 1
    dfs = [0]
    while dfs:
        v = dfs[-1]
        if next_edge[v] < len(adj[v]):
            to = adj[v][next_edge[v]]
            next_edge[v] += 1
            if to == parent[v]:
                continue
            if tin[to] == -1:
                parent[to] = v
                tin[to] = low[to] = timer
                timer += 1
                dfs.append(to)
                order.append(to)
            else:
                low[v] = min(low[v], tin[to])
        else:
            dfs.pop()
            if parent[v] != -1:
                low[parent[v]] = min(low[parent[v]], low[v])

    is_bridge = [False] * n
    for v in order:
        if parent[v] != -1:
            is_bridge[v] = low[v] > tin[parent[v]]

    # Nodes joined by non-bridge edges form one group; each group becomes one node of a tree.
    comp = [0] * n
    groups = 0
    for v in order:
        if parent[v] == -1 or is_bridge[v]:
            comp[v] = groups
            groups += 1
        else:
            comp[v] = comp[parent[v]]

    tree = [[] for _ in range(groups)]
    for v in order:
        if is_bridge[v]:
            a, b = comp[parent[v]], comp[v]
            tree[a].append(b)
            tree[b].append(a)

    depth = [0] * groups
    up0 = [0] * groups
    seen = [False] * groups
    seen[0] = True
    queue = [0]
    for x in queue:
        for y in tree[x]:
            if not seen[y]:
                seen[y] = True
                depth[y] = depth[x] + 1
                up0[y] = x
                queue.append(y)

    levels = max(1, groups.bit_length())
    up = [up0]
    for k in range(1, levels):
        prev = up[-1]
        up.append([prev[prev[x]] for x in range(groups)])

    def lca(a: int, b: int) -> int:
        if depth[a] < depth[b]:
            a, b = b, a
        diff = depth[a] - depth[b]
        k = 0
        while diff:
            if diff & 1:
                a = up[k][a]
            diff >>= 1
            k += 1
        if a == b:
            return a
        for k in range(levels - 1, -1, -1):
            if up[k][a] != up[k][b]:
                a, b = up[k][a], up[k][b]
        return up[0][a]

    def dist(a: int, b: int) -> int:
        return depth[a] + depth[b] - 2 * depth[lca(a, b)]

    answers = []
    for A, B, C, D in queries:
        a, b, c, d = comp[A], comp[B], comp[C], comp[D]
        ab, cd = dist(a, b), dist(c, d)
        ac, bd = dist(a, c), dist(b, d)
        ad, bc = dist(a, d), dist(b, c)
        # Bridges on the path from C to D that also lie on the path from A to B stop being bridges.
        # Pair the four ends the other way: each shared bridge is in ab + cd twice, and in the shorter pairing not at all.
        both = ab + cd
        straight, crossed = ac + bd, ad + bc
        shorter = min(straight, crossed)
        saved = both - shorter
        overlap = max(0, saved) // 2
        answers.append(cd - overlap)
    return answers
