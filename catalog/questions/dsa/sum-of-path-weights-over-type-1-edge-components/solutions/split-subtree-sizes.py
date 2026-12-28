MOD = 10**9 + 7


def sum_good_paths(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n + 1)]
    for u, v, kind, w in edges:
        if kind == 1:
            adj[u].append((v, w))
            adj[v].append((u, w))
    seen = [False] * (n + 1)
    parent = [0] * (n + 1)
    parent_weight = [0] * (n + 1)
    size = [1] * (n + 1)
    total = 0
    for start in range(1, n + 1):
        if seen[start]:
            continue
        seen[start] = True
        order = []  # this group's vertices, each one after its parent
        stack = [start]
        while stack:
            x = stack.pop()
            order.append(x)
            for y, w in adj[x]:
                if not seen[y]:
                    seen[y] = True
                    parent[y] = x
                    parent_weight[y] = w
                    stack.append(y)
        comp = len(order)
        for child in reversed(order[1:]):  # order[0] has no edge above it
            below = size[child]
            above = comp - below
            pairs = below * above  # the good pairs whose path crosses the edge above child
            weight = parent_weight[child]
            adds = weight * pairs
            total = (total + adds) % MOD
            up = parent[child]
            size[up] += below
    return total
