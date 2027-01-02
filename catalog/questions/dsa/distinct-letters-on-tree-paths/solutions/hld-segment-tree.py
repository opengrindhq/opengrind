def distinct_letters_on_paths(n: int, letters: str, edges: list[list[int]], ops: list[list[int]]) -> int:
    MOD = 1_000_000_007
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    parent = [-1] * n
    depth = [0] * n
    order = []
    stack = [0]
    while stack:
        u = stack.pop()
        order.append(u)
        for w in adj[u]:
            if w != parent[u]:
                parent[w] = u
                depth[w] = depth[u] + 1
                stack.append(w)
    size = [1] * n
    for u in reversed(order):
        if parent[u] >= 0:
            size[parent[u]] += size[u]
    heavy = [-1] * n
    for u in range(n):
        p = parent[u]
        if p >= 0 and (heavy[p] == -1 or size[u] > size[heavy[p]]):
            heavy[p] = u
    head = [0] * n
    pos = [0] * n
    line = []
    stack = [0]
    while stack:
        top = stack.pop()
        u = top
        while u != -1:
            head[u] = top
            pos[u] = len(line)
            line.append(u)
            for w in adj[u]:
                if w != parent[u] and w != heavy[u]:
                    stack.append(w)
            u = heavy[u]
    tree = [0] * (2 * n)
    for u in range(n):
        tree[n + pos[u]] = 1 << (ord(letters[u]) - 97)
    for i in range(n - 1, 0, -1):
        tree[i] = tree[2 * i] | tree[2 * i + 1]

    def range_or(start, end):
        res = 0
        l = n + start
        r = n + end + 1
        while l < r:
            if l & 1:
                node = l
                block = tree[node]
                res |= block
                l += 1
            if r & 1:
                r -= 1
                node = r
                block = tree[node]
                res |= block
            l >>= 1
            r >>= 1
        return res

    def set_letter(u, x):
        i = n + pos[u]
        tree[i] = 1 << x
        while i > 1:
            i >>= 1
            left = tree[2 * i]
            right = tree[2 * i + 1]
            both = left | right
            tree[i] = both

    def path_letters(u, v):
        found = 0
        while head[u] != head[v]:
            if depth[head[u]] < depth[head[v]]:
                u, v = v, u
            top = head[u]
            up = parent[top]
            start, end = pos[top], pos[u]
            piece = range_or(start, end)
            found |= piece
            u = up
        if depth[u] > depth[v]:
            u, v = v, u
        start, end = pos[u], pos[v]
        piece = range_or(start, end)
        found |= piece
        return found

    total = 0
    power = 1
    for kind, a, b in ops:
        if kind == 1:
            set_letter(a, b)
        else:
            count = bin(path_letters(a, b)).count('1')
            power = power * 3 % MOD
            total = (total + count * power) % MOD
    return total
