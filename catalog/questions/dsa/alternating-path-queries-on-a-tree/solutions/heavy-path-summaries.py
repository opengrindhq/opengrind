def alternating_path_queries(heights: list[int], edges: list[int], queries: list[int]) -> list[bool]:
    n = len(heights)
    adj = [[] for _ in range(n)]
    for i in range(0, len(edges), 2):
        a, b = edges[i], edges[i + 1]
        adj[a].append(b)
        adj[b].append(a)

    # Root the tree at city 0, then find parents, depths, subtree sizes and heavy children.
    parent = [-1] * n
    depth = [0] * n
    order = []
    seen = [False] * n
    seen[0] = True
    todo = [0]
    while todo:
        v = todo.pop()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                depth[w] = depth[v] + 1
                todo.append(w)
    size = [1] * n
    heavy = [-1] * n
    for v in reversed(order):
        p = parent[v]
        if p >= 0:
            size[p] += size[v]
            if heavy[p] == -1 or size[v] > size[heavy[p]]:
                heavy[p] = v

    # Lay out each heavy chain on consecutive positions, so a chain is one range.
    head = [0] * n
    pos = [0] * n
    cur = 0
    work = [0]
    while work:
        top = work.pop()
        u = top
        while u != -1:
            head[u] = top
            pos[u] = cur
            cur += 1
            for w in adj[u]:
                if w != parent[u] and w != heavy[u]:
                    work.append(w)
            u = heavy[u]

    values = [0] * n
    for v in range(n):
        values[pos[v]] = heights[v]
    tree = [None] * (4 * n)

    # A summary is (ok, first height, last height, first step direction, last step direction).
    # None is the empty run.
    def merge(a, b):
        if a is None:
            return b
        if b is None:
            return a
        if not (a[0] and b[0]):
            return (False, a[1], b[2], 0, 0)
        d = (b[1] > a[2]) - (b[1] < a[2])
        ok = d != 0 and d != a[4] and d != b[3]
        fdir = a[3] if a[3] != 0 else d
        ldir = b[4] if b[4] != 0 else d
        return (ok, a[1], b[2], fdir, ldir)

    def flip(a):
        if a is None:
            return None
        return (a[0], a[2], a[1], -a[4], -a[3])

    def build(node, lo, hi):
        if lo == hi:
            tree[node] = (True, values[lo], values[lo], 0, 0)
            return
        mid = (lo + hi) // 2
        build(2 * node, lo, mid)
        build(2 * node + 1, mid + 1, hi)
        tree[node] = merge(tree[2 * node], tree[2 * node + 1])

    def set_value(node, lo, hi, i, v):
        if lo == hi:
            tree[node] = (True, v, v, 0, 0)
            return
        mid = (lo + hi) // 2
        if i <= mid:
            set_value(2 * node, lo, mid, i, v)
        else:
            set_value(2 * node + 1, mid + 1, hi, i, v)
        tree[node] = merge(tree[2 * node], tree[2 * node + 1])

    def query(node, lo, hi, l, r):
        if r < lo or hi < l:
            return None
        if l <= lo and hi <= r:
            return tree[node]
        mid = (lo + hi) // 2
        return merge(query(2 * node, lo, mid, l, r), query(2 * node + 1, mid + 1, hi, l, r))

    def path_ok(x, y):
        left = None
        right = None
        while head[x] != head[y]:
            if depth[head[x]] >= depth[head[y]]:
                left = merge(left, flip(query(1, 0, n - 1, pos[head[x]], pos[x])))
                x = parent[head[x]]
            else:
                right = merge(query(1, 0, n - 1, pos[head[y]], pos[y]), right)
                y = parent[head[y]]
        if pos[x] >= pos[y]:
            middle = flip(query(1, 0, n - 1, pos[y], pos[x]))
        else:
            middle = query(1, 0, n - 1, pos[x], pos[y])
        total = merge(merge(left, middle), right)
        return total is None or total[0]

    build(1, 0, n - 1)
    answers = []
    for i in range(0, len(queries), 3):
        kind, x, y = queries[i], queries[i + 1], queries[i + 2]
        if kind == 1:
            set_value(1, 0, n - 1, pos[x], y)
        else:
            answers.append(path_ok(x, y))
    return answers
