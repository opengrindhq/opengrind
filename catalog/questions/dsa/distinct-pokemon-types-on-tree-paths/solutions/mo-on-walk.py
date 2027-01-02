def count_distinct_types(n: int, roads: list[list[int]], types: list[int], queries: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for x, y in roads:
        adj[x].append(y)
        adj[y].append(x)
    # Walk the tree from city 0, recording each city on entry and on exit.
    parent = [0] * n
    depth = [0] * n
    tin = [0] * n
    tout = [0] * n
    it = [0] * n
    seen = [False] * n
    seen[0] = True
    walk = [0]
    stack = [0]
    while stack:
        v = stack[-1]
        if it[v] < len(adj[v]):
            w = adj[v][it[v]]
            it[v] += 1
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                depth[w] = depth[v] + 1
                tin[w] = len(walk)
                walk.append(w)
                stack.append(w)
        else:
            stack.pop()
            tout[v] = len(walk)
            walk.append(v)
    # up[k][v] is the city 2^k roads above v.
    LOG = max(1, n.bit_length())
    up = [parent]
    for k in range(1, LOG):
        prev = up[-1]
        up.append([prev[prev[v]] for v in range(n)])

    # The city where the climbs from a and b meet.
    def lca(a, b):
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
        for k in range(LOG - 1, -1, -1):
            if up[k][a] != up[k][b]:
                a, b = up[k][a], up[k][b]
        return up[0][a]

    ids = {}
    col = [ids.setdefault(t, len(ids)) for t in types]
    cnt = [0] * len(ids)
    inc = [False] * n
    distinct = 0

    # A city counts while the stretch holds exactly one of its two entries.
    def flip(pos):
        nonlocal distinct
        x = walk[pos]
        c = col[x]
        if inc[x]:
            inc[x] = False
            cnt[c] -= 1
            if cnt[c] == 0:
                distinct -= 1
        else:
            inc[x] = True
            cnt[c] += 1
            if cnt[c] == 1:
                distinct += 1

    m = len(queries)
    qs = []
    for j, (u, v) in enumerate(queries):
        if tin[u] > tin[v]:
            u, v = v, u
        # The stretch of the walk that holds this path. Its meeting city is missing unless it is u itself.
        meet = lca(u, v)
        left = tin[u] if meet == u else tout[u]
        right = tin[v]
        extra = -1 if meet == u else meet
        qs.append((left, right, extra, j))
    # Sort by the block of the left end, then by the right end, up in one block and down in the next.
    block = max(1, len(walk) // max(1, int(m ** 0.5)))
    qs.sort(key=lambda q: (q[0] // block, q[1] if (q[0] // block) % 2 == 0 else -q[1]))
    answer = [0] * m
    cl, cr = 0, -1
    for l, r, extra, idx in qs:
        while cr < r:
            cr += 1
            flip(cr)
        while cl > l:
            cl -= 1
            flip(cl)
        while cr > r:
            flip(cr)
            cr -= 1
        while cl < l:
            flip(cl)
            cl += 1
        ans = distinct
        if extra >= 0 and cnt[col[extra]] == 0:
            ans += 1
        answer[idx] = ans
    return answer
