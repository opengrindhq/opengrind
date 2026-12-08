def min_operations_queries(n: int, edges: list[list[int]], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the root counts of both ends are used as they are, without removing the counts above the top node.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    log = 1
    while (1 << log) < n:
        log += 1
    depth = [0] * n
    parent = [0] * n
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
    up = [parent]
    for j in range(1, log):
        prev = up[-1]
        up.append([prev[prev[v]] for v in range(n)])

    def lca(a: int, b: int) -> int:
        if depth[a] < depth[b]:
            a, b = b, a
        diff = depth[a] - depth[b]
        j = 0
        while diff:
            if diff & 1:
                a = up[j][a]
            diff >>= 1
            j += 1
        if a == b:
            return a
        for j in range(log - 1, -1, -1):
            if up[j][a] != up[j][b]:
                a, b = up[j][a], up[j][b]
        return parent[a]

    answers = []
    for a, b in queries:
        top = lca(a, b)
        length = depth[a] + depth[b] - 2 * depth[top]
        ca, cb = cnt[a], cnt[b]
        best = max(ca[w] + cb[w] for w in range(1, 27))
        answers.append(length - best)
    return answers
