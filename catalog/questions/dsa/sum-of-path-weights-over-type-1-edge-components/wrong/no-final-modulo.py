def sum_good_paths(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: the same sums as the optimal method, but the modulo is never applied.
    adj = [[] for _ in range(n + 1)]
    for u, v, t, w in edges:
        if t == 1:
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
        order = []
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
        for x in reversed(order[1:]):
            total += parent_weight[x] * size[x] * (comp - size[x])
            size[parent[x]] += size[x]
    return total
