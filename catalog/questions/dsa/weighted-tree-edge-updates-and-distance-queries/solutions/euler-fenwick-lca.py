def weighted_tree_query_sum(n: int, edges: list[list[int]], queries: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    parent = [-1] * n
    weight = [0] * n
    depth = [0] * n
    tin = [0] * n
    order = []
    stack = [0]
    while stack:
        u = stack.pop()
        tin[u] = len(order)
        order.append(u)
        for v, w in adj[u]:
            if v != parent[u]:
                parent[v] = u
                weight[v] = w
                depth[v] = depth[u] + 1
                stack.append(v)
    size = [1] * n
    for u in reversed(order):
        if parent[u] >= 0:
            size[parent[u]] += size[u]
    tout = [tin[u] + size[u] - 1 for u in range(n)]
    LOG = max(1, n.bit_length())
    up = [[0 if p < 0 else p for p in parent]]
    for k in range(1, LOG):
        prev = up[-1]
        up.append([prev[prev[v]] for v in range(n)])
    bit = [0] * (n + 1)

    def add(i, delta):
        i += 1
        while i <= n:
            bit[i] += delta
            i += i & -i

    def point(i):
        i += 1
        s = 0
        while i > 0:
            s += bit[i]
            i -= i & -i
        return s

    def lca(a, b):
        if depth[a] < depth[b]:
            a, b = b, a
        diff = depth[a] - depth[b]
        k = 0
        while diff:
            digit = diff & 1
            if digit:
                a = up[k][a]
            diff >>= 1
            k += 1
        if a == b:
            return a
        for j in range(LOG - 1, -1, -1):
            if up[j][a] != up[j][b]:
                a, b = up[j][a], up[j][b]
        return up[0][a]

    for c in range(n):
        add(tin[c], weight[c])
        add(tout[c] + 1, -weight[c])
    total = 0
    for kind, x, y, w in queries:
        if kind == 1:
            child = x if parent[x] == y else y
            change = w - weight[child]
            weight[child] = w
            add(tin[child], change)
            add(tout[child] + 1, -change)
        else:
            meet = lca(x, y)
            to_x = point(tin[x])
            to_y = point(tin[y])
            to_meet = point(tin[meet])
            answer = to_x + to_y - 2 * to_meet
            total += answer
    return total
