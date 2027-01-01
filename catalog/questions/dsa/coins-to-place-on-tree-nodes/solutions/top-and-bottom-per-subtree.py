def placed_coins(edges: list[list[int]], cost: list[int]) -> list[int]:
    n = len(cost)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    todo = [0]
    while todo:
        v = todo.pop()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                todo.append(w)
    size = [1] * n
    top = [None] * n
    low = [None] * n
    for v in reversed(order):
        pool = {v}
        for w in adj[v]:
            if w != parent[v]:
                size[v] += size[w]
                pool.update(top[w])
                pool.update(low[w])
        ranked = sorted(pool, key=lambda x: cost[x])
        low[v] = ranked[:2]
        top[v] = ranked[-3:]
    coins = []
    for u in range(n):
        if size[u] < 3:
            coins.append(1)
            continue
        hi = top[u]
        lo = low[u]
        third, second, largest = cost[hi[0]], cost[hi[1]], cost[hi[2]]
        smallest, next_smallest = cost[lo[0]], cost[lo[1]]
        product_top = largest * second * third
        product_mixed = largest * smallest * next_smallest
        coins.append(max(product_top, product_mixed, 0))
    return coins
