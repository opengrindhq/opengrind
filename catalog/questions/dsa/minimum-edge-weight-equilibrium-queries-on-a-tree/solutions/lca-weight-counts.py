def min_operations_queries(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    log = 1
    while (1 << log) < n:
        log += 1
    depth = [None] * n
    depth[0] = 0
    parent = [0] * n
    # cnt[v][w] is how many edges of weight w lie between the root and v.
    cnt = [None] * n
    cnt[0] = [0] * 27
    seen = [False] * n
    seen[0] = True
    order = [0]
    for v in order:
        for u, w in adj[v]:
            if not seen[u]:
                seen[u] = True
                parent[u] = v
                depth[u] = depth[v] + 1
                cnt[u] = cnt[v][:]
                cnt[u][w] += 1
                order.append(u)
    # up[j][v] is the node 2^j edges above v. A jump past the root stays on the root.
    up = [parent]
    for j in range(1, log):
        prev = up[-1]
        up.append([prev[prev[v]] for v in range(n)])

    def lca(x: int, y: int) -> int:
        if depth[x] < depth[y]:
            x, y = y, x
        gap = depth[x] - depth[y]
        j = 0
        while gap:
            if gap & 1:
                to_x = up[j][x]
                x = to_x
            gap >>= 1
            j += 1
        if x == y:
            return x
        for j in range(log - 1, -1, -1):
            to_x, to_y = up[j][x], up[j][y]
            if to_x != to_y:
                x, y = to_x, to_y
        return parent[x]

    answers = []
    for a, b in queries:
        top = lca(a, b)
        length = depth[a] + depth[b] - 2 * depth[top]
        ca, cb, ct = cnt[a], cnt[b], cnt[top]
        # The edges above the top node are in both ca and cb, so ct is taken away twice.
        on_path = [ca[w] + cb[w] - 2 * ct[w] for w in range(27)]
        best = max(on_path)
        changes = length - best
        answers.append(changes)
    return answers
