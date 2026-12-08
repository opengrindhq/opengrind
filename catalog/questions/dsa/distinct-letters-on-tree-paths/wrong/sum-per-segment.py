def distinct_letters_on_paths(n: int, letters: str, edges: list[list[int]], ops: list[list[int]]) -> int:
    # Wrong on purpose: each chain piece of the path counts its own distinct letters, and the counts are added.
    MOD = 1_000_000_007
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    parent = [-1] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        u = stack.pop()
        order.append(u)
        for w in adj[u]:
            if not seen[w]:
                seen[w] = True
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
    counter = 0
    stack = [0]
    while stack:
        top = stack.pop()
        u = top
        while u != -1:
            head[u] = top
            pos[u] = counter
            counter += 1
            for w in adj[u]:
                if w != parent[u] and w != heavy[u]:
                    stack.append(w)
            u = heavy[u]
    tree = [0] * (2 * n)
    for u in range(n):
        tree[n + pos[u]] = 1 << (ord(letters[u]) - 97)
    for i in range(n - 1, 0, -1):
        tree[i] = tree[2 * i] | tree[2 * i + 1]

    def range_or(l, r):
        res = 0
        l += n
        r += n + 1
        while l < r:
            if l & 1:
                res |= tree[l]
                l += 1
            if r & 1:
                r -= 1
                res |= tree[r]
            l >>= 1
            r >>= 1
        return res

    def set_letter(u, x):
        i = n + pos[u]
        tree[i] = 1 << x
        i >>= 1
        while i:
            tree[i] = tree[2 * i] | tree[2 * i + 1]
            i >>= 1

    def path_count(u, v):
        count = 0
        while head[u] != head[v]:
            if depth[head[u]] < depth[head[v]]:
                u, v = v, u
            count += bin(range_or(pos[head[u]], pos[u])).count('1')
            u = parent[head[u]]
        if depth[u] > depth[v]:
            u, v = v, u
        return count + bin(range_or(pos[u], pos[v])).count('1')

    total = 0
    power = 1
    for kind, a, b in ops:
        if kind == 1:
            set_letter(a, b)
        else:
            power = power * 3 % MOD
            total = (total + path_count(a, b) * power) % MOD
    return total
